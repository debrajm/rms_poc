using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.PaymentProcessing;
using EsaySoft.Rms.API.Service.IService.Security;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.Resources;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EsaySoft.Rms.API.Service.PaymentProcessingService
{
    public class PaymentProcessEngine : IPaymentProcessEngine
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentProcessEngine> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IPaymentProcessEngineRepository _paymentProcessEngineRepository;
        private readonly IBillingEngineRepository _billingEngineRepository;
        protected readonly ISignedInUserService _signedInUserService;

        public PaymentProcessEngine(IConfiguration configuration,
                                    IStringLocalizer<SharedResource> localizer,
                                    IPaymentProcessEngineRepository paymentProcessEngineRepository,
                                    IBillingEngineRepository billingEngineRepository,
                                    ISignedInUserService signedInUserService)
        {
            _configuration = configuration;
            _localizer = localizer;
            _paymentProcessEngineRepository = paymentProcessEngineRepository;
            _billingEngineRepository = billingEngineRepository;
            _signedInUserService = signedInUserService;
        }

        #region Daily Payment process

        // Perform Daily Payment Processing by allocating payments to billing components based on precedence
        public async Task<(bool Success, string Message)> DailyPaymentProcessing(DateTime current_date, CancellationToken cancellationToken = default)
        {
            var utilityType = _signedInUserService.CurrentUtilityName();
            int batchSize = Convert.ToInt32(_configuration["Settings:BillingBatchLimit"] ?? "5000");
            int monthId = 0;
            int yearId = 0;
            int billGroupId = 0;
            string fileNamePrefix = FileNamePrefix.DailyPaymentProcess.ToString();
            // create batch record
            var batchInfo = await _billingEngineRepository.SaveBatchProcessInfoAsync(billGroupId, yearId,
                                                monthId, utilityType, fileNamePrefix, cancellationToken).ConfigureAwait(false);
            var sw = Stopwatch.StartNew();
            long totalInserted = 0;

            // 1) Load financial year (single quick query)
            var finYr = await _paymentProcessEngineRepository.GetFinYearDetailsAsync(current_date, cancellationToken);

            if (finYr == null)
                return (false, _localizer["FinYearNotFound"] ?? "Financial year not found.");

            // 2) Load all unprocessed payment collection details BEFORE current_date
            var payments = await _paymentProcessEngineRepository.GetAllPaymentCollectionAsync(current_date, cancellationToken);

            if (payments == null || payments.Count == 0)
                return (false, _localizer["NoPaymentFound"] ?? "Payment details not found.");

            // 3) Distinct bill ids and load billing details once (one DB round trip)
            var billIds = payments.Where(p => p.Billrefid.HasValue).Select(p => new { p.Billrefid, p.BillingHeaderId}).Distinct().ToList();
            if (billIds.Count == 0)
                return (false, _localizer["NoBillFound"] ?? "No bill references.");

            // Load arrear amounts for bills (to check if any arrears exist)
            var billingArrearDetails = _paymentProcessEngineRepository.GetArrearAmountsAsync(billIds.Select(hdrid => hdrid.BillingHeaderId).ToList(), cancellationToken).Result;
            //if (billingArrearDetails == null || billingArrearDetails.Count == 0)
                //return (false, _localizer["NoArrearFound"] ?? "Arrear details not found.");
            
            // Filter out bills with arrears > 0
            var billingDetails = await _paymentProcessEngineRepository.GetAllBillingDetailsAsync(billIds.Select(id => id.BillingHeaderId).ToList(), cancellationToken).ConfigureAwait(false);
            if (billingDetails == null || billingDetails.Count == 0)
                return (false, _localizer["NoBillingFound"] ?? "Billing details not found.");

            // 4) Build in-memory maps (one-pass)
            var (dueAmtMap, billToCategory) = BuildDueAmountMaps(billingDetails);

            // 5) Load precedences once for all categories
            var categories = billToCategory.Values.Distinct().ToList();
            var precedences = await _paymentProcessEngineRepository.GetAllPaymentPrecedenceAsync(categories, cancellationToken);
            var precedenceMap = BuildPrecedenceMap(precedences);

            // 6) Process in batches to keep memory and transaction sizes bounded
            long totalPayments = payments.Count;
            for (int batchStart = 0; batchStart < totalPayments; batchStart += batchSize)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var batch = payments.Skip(batchStart).Take(batchSize).ToList();

                var (monthlyInserts, billingUpdates, paymentCollectionIds) = ProcessPaymentBatch(
                    batch, dueAmtMap, billToCategory, precedenceMap, finYr, current_date);

                // Persist entire batch in repository (transaction and fast bulk ops are inside)
                await _paymentProcessEngineRepository.InsertDailyProcessAsync(monthlyInserts, billingUpdates, paymentCollectionIds, batchSize, cancellationToken);
            }

            sw.Stop();
            // update batch info
            await _billingEngineRepository.UpdateBatchProcessInfoAsync(batchInfo, true, totalInserted,
                                                totalPayments, sw.Elapsed.Ticks,
                                                sw.Elapsed.TotalMinutes, null, cancellationToken).ConfigureAwait(false);
            //_logger.LogInformation("DailyPaymentProcessing finished. Processed: {0} payments. Elapsed: {1} ms", payments.Count, sw.ElapsedMilliseconds);
            return (true, _localizer["PaymentProcessSuccess"] ?? "Payment Process Success.");
        }

        // Build dictionaries for Due Amount Maps
        private static (Dictionary<long, Dictionary<long, decimal>> dueAmtMap,
                        Dictionary<long, int> billToCategory) BuildDueAmountMaps(List<BillingHdrDetailsViewModel> billingDetails)
        {
            var dueAmtMap = new Dictionary<long, Dictionary<long, decimal>>(capacity: Math.Max(16, billingDetails.Count));
            var billToCategory = new Dictionary<long, int>(capacity: Math.Max(16, billingDetails.Count));

            foreach (var bd in billingDetails)
            {
                if (!bd.BillNo.HasValue) continue;
                long billNo = bd.BillNo.Value;
                if (!dueAmtMap.TryGetValue(billNo, out var compMap))
                {
                    compMap = new Dictionary<long, decimal>();
                    dueAmtMap[billNo] = compMap;
                }

                long compId = bd.TariffComponentId ?? 0L;
                decimal due = bd.DueAmount ?? 0m;
                compMap[compId] = due;

                if (!billToCategory.ContainsKey(billNo) && bd.TariffCategoryId.HasValue)
                    billToCategory[billNo] = bd.TariffCategoryId.Value;
            }

            return (dueAmtMap, billToCategory);
        }

        // Build dictionaries for Payment Precedence map
        private static Dictionary<int, List<long>> BuildPrecedenceMap(List<PaymentPrecedenceViewModel> precedences)
        {
            var map = new Dictionary<int, List<long>>(capacity: Math.Max(4, precedences.Count));
            foreach (var p in precedences)
            {
                if (!map.TryGetValue(p.TariffCategoryId, out var list))
                {
                    list = new List<long>();
                    map[p.TariffCategoryId] = list;
                }
                list.Add(p.TariffComponentId);
            }
            return map;
        }

        // Core allocation logic — pure in-memory, single-pass per payment record
        private (List<Monthlypaymentprocess> MonthlyInserts,
                 List<(long BillNo, long TariffComponentId, decimal NewDue)> BillingUpdates,
                 List<long> PaymentCollectionDetailIds) ProcessPaymentBatch(
                                                            List<PaymentCollectionDetailsViewModel> batch,
                                                            Dictionary<long, Dictionary<long, decimal>> dueMap,
                                                            Dictionary<long, int> billToCategory,
                                                            Dictionary<int, List<long>> precedenceMap,
                                                            FinancialYearDetailViewModel finYr,
                                                            DateTime currentDate)
        {
            var monthlyInserts = new List<Monthlypaymentprocess>(batch.Count);
            var billingUpdates = new List<(long BillNo, long TariffComponentId, decimal NewDue)>();
            var paymentCollectionDetailIds = new List<long>(batch.Count);

            foreach (var rec in batch)
            {
                // mark for processed by default (if nothing else)
                long pcDetailId = rec.Paymentcollectionid;
                paymentCollectionDetailIds.Add(pcDetailId);

                var billNo = rec.Billrefid;
                if (!billNo.HasValue) continue; // nothing to allocate

                decimal creditBalance = rec.ConsumerCredit ?? 0m;
                decimal paidAmountRaw = rec.Paidamount;
                decimal effectivePaid = creditBalance >= 0 ? paidAmountRaw : (paidAmountRaw - creditBalance);
                if (effectivePaid <= 0) continue;

                if (!dueMap.TryGetValue(billNo.Value, out var compMapForBill)) continue;

                int tariffCat = billToCategory.TryGetValue(billNo.Value, out var cat) ? cat : 0;
                if (!precedenceMap.TryGetValue(tariffCat, out var precedenceList) || precedenceList.Count == 0)
                {
                    // fallback to keys enumeration (deterministic)
                    precedenceList = compMapForBill.Keys.OrderBy(k => k).ToList();
                }

                decimal remainingPaid = effectivePaid;
                var allocations = new List<(long CompId, decimal Paid, decimal OldDue, decimal NewDue)>(precedenceList.Count);

                // allocate in precedence order - update compMapForBill
                foreach (var compId in precedenceList)
                {
                    if (remainingPaid <= 0) break;

                    compMapForBill.TryGetValue(compId, out var compDue);
                    if (compDue <= 0) continue;

                    decimal pay = (remainingPaid >= compDue) ? compDue : remainingPaid;
                    decimal newDue = compDue - pay;
                    allocations.Add((compId, pay, compDue, newDue));

                    // update in-memory map for subsequent components (single-pass)
                    compMapForBill[compId] = newDue;
                    remainingPaid -= pay;
                }

                if (allocations.Count == 0) continue;

                // create Monthlypaymentprocess + Monthlypaymentprocessdetail graph
                var mp = new Monthlypaymentprocess
                {
                    Consumerid = rec.Consumerid,
                    Billinggroupid = (int?)rec.Billinggroupid,
                    Monthlypaymentprocessyear = currentDate.Year,
                    Monthlypaymentprocessmonth = currentDate.Month,
                    Paymentcollectionid = rec.Paymentcollectionid,
                    Tariffcategoryid = billToCategory.TryGetValue(billNo.Value, out var tcat) ? tcat : (int?)null,
                    Payableamount = rec.Payableamount,
                    Paidamount = rec.Paidamount,
                    Dueamount = rec.Payableamount - rec.Paidamount,
                    Finyearid = finYr.Finyearid,
                    Finyeardetailid = finYr.Id,
                    CreatedOn = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
                    IsActive = true,
                    Paymentprocessstatus = PaymentCollectionStatus.Completed.ToString()
                };

                var details = new List<Monthlypaymentprocessdetail>(allocations.Count);
                foreach (var a in allocations)
                {
                    details.Add(new Monthlypaymentprocessdetail
                    {
                        Monthlypaymentprocessid = mp.Monthlypaymentprocessid,
                        Paymentcollectionid = rec.Paymentcollectionid,
                        Tariffcategoryid = mp.Tariffcategoryid,
                        Tariffcomponentid = a.CompId,
                        Componentamount = a.OldDue,
                        Componentpaidamount = a.Paid,
                        Componentdueamount = a.NewDue,
                        Totaladjustmentamount = a.Paid,
                        Paymentprocessstatus = PaymentCollectionStatus.Completed.ToString(),
                        CreatedOn = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
                        IsActive = true
                    });

                    billingUpdates.Add((billNo.Value, a.CompId, a.NewDue));
                }

                mp.Monthlypaymentprocessdetails = details;
                monthlyInserts.Add(mp);
            }

            return (monthlyInserts, billingUpdates, paymentCollectionDetailIds);
        }

        #endregion
    }


}

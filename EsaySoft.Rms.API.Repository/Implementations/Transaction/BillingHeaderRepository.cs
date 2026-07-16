using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class BillingHeaderRepository : Repository<BillingHeader>, IBillingHeaderRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public BillingHeaderRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _context = dbContext;
            _genericMethodUtility = geneticDataProcessService;
        }

        public async Task<BillingHeader?> GetBillingHeaderByBillId(long billId)
        {
            return await _context.BillingHeaders.FirstOrDefaultAsync(b => b.BillNo.Equals(billId));
        }

        public async Task<BillingHeader?> GetBillingHeaderById(long id)
        {
            return await _context.BillingHeaders.FirstOrDefaultAsync(b => b.BillingHeaderId.Equals(id));
        }

        /// <summary>
        /// Method to get consumer 360 billing details
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360BillingViewModel>, int)> GetConsumer360BillingDetails(Consumer360SearchParam param)
        {
            var _data = await (from bh in _context.BillingHeaders.AsNoTracking()
                               join fd in _context.FinancialYearDetails.AsNoTracking() on bh.FinyearDetailId equals fd.Id
                               join f in _context.FinancialYears.AsNoTracking() on bh.FinyearId equals f.Id
                               join cwm in _context.ConsumerWiseMeters.AsNoTracking() on bh.ConsumerId equals cwm.ConsumerId
                               join mr in _context.Meterreadings
                                   on new
                                   {
                                       MeterNo = cwm.MeterNo,
                                       FinyearDetailId = (int?)bh.FinyearDetailId,
                                       FinyearId = (int?)bh.FinyearId
                                   }
                                   equals new
                                   {
                                       MeterNo = mr.Meterid,
                                       FinyearDetailId = mr.Finyeardetailid,
                                       FinyearId = mr.Finyearid
                                   }
                               where bh.ConsumerId == param.ConsumerId
                               orderby fd.Startdate descending
                               select new Consumer360BillingViewModel
                               {
                                   BillId = bh.BillingHeaderId,
                                   BillMonth = fd.Monthname + "-" + f.Finyearname,
                                   BillNo = bh.BillNo,
                                   BillDate = bh.BillDate,
                                   PreviousReading = mr.Meterpastreading,
                                   CurrentReading = mr.Metercurrreading,
                                   Consumption = bh.TotalConsumtionUnit,
                                   UnitCharges = bh.UnitCharges,
                                   TaxAmount = bh.TotalTaxAmount,
                                   Subsidy = bh.TotalSubsidyAmount,
                                   Arrear = bh.ArrearAmount,
                                   Rebate = bh.TotalRebateAmount,
                                   CurrentBillAmount = bh.TotalBillAmount,
                                   TotalBillMonth = bh.CurrentDueAmount,
                                   ReadingDate = mr.Metercurrentreadingddate,
                                   BillDueDate = bh.BillDueDate,
                                   ChangeType = "",
                                   ReceiptFilePath = bh.ReceiptFilePath
                               }).ToListAsync();

            var query = await (from bd in _context.BillingDetails
                               join bh in _context.BillingHeaders on bd.BillHeaderId equals bh.BillingHeaderId
                               join t in _context.Tariffcomponents on bd.TariffComponentId equals t.TariffComponentId
                               group new { bd, bh, t } by new { bh.BillingHeaderId, bd.BillNo, t.CategoryTypeId } into g
                               select new
                               {
                                   Id = g.Key.BillingHeaderId,
                                   BillNo = g.Key.BillNo,
                                   CategoryType = g.Key.CategoryTypeId,
                                   Amount = g.Sum(x => x.bd.CalculatedAmount ?? 0)
                               }).ToListAsync();

            if (query != null && query.Count > 0)
            {
                foreach (var item in query)
                {
                    var bill = _data.FirstOrDefault(x => x.BillId == item.Id && x.BillNo == item.BillNo);
                    if (bill != null)
                    {
                        if (item.CategoryType == (int)ComponentCategoryEnum.Revenue)
                        {
                            bill.UnitCharges = item.Amount;
                        }
                        else if (item.CategoryType == (int)ComponentCategoryEnum.Tax)
                        {
                            bill.TaxAmount = item.Amount;
                        }
                    }
                }
            }

            int total = _data.Count();
            _data = _genericMethodUtility.UsePagingSortingInData(_data, param.PageNo, param.PageSize, "billDate", false);
            var result = _data.ToList();

            return (result, total);
        }

        public async Task<List<BillingHeaderViewModelv2>> GetBillingHeadersDetailAsync(BillGenerationRequestModel param)
        {
            // -----------------------------
            // Base query (NO print logic yet)
            // -----------------------------
            IQueryable<BillingHeader> baseQuery = _context.BillingHeaders
                .AsNoTracking()
                .Where(b =>
                    b.BillingGroupId == param.BillGroupId &&
                    b.FinyearId == param.FinYearId &&
                    b.FinyearDetailId == param.FinYearDetailId &&
                    b.AdminHierarchyId == param.AdminHierarchyId &&
                    b.BillStatus != null && b.BillStatus.Trim().ToLower() == BillStatus.Validated.ToString().ToLower() &&
                    !b.IsCancel
                );

            // ---------------------------------------------
            // Apply print rules ONLY for BULK PRINT JOB
            // ---------------------------------------------
            if (string.Equals(
                    param.JobType?.Trim(),
                    JobName.GasBillGenerationBulkJob.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                // 🔴 Cancellation happened → reprint snapshot + new bills
                baseQuery = baseQuery.Where(b =>
                    b.BulkPrintDate == null ||
                    (b.BulkPrintDate != null && b.IsCancel == false)
                );
            }
            else if (string.Equals(
                param.JobType?.Trim(),
                JobName.GasBillGenerationJob.ToString(),
                StringComparison.OrdinalIgnoreCase))
            {
                // Individual print logic (unchanged)
                baseQuery = baseQuery.Where(b =>
                    b.IndividualPrintDate == null ||
                    b.IndividualPrintDate < b.BillDate);
            }

            // -----------------------------
            // Projection (ONLY required fields)
            // -----------------------------
            var billingHeaders = await baseQuery
                .Select(b => new BillingHeaderViewModelv2
                {
                    BillingHeaderId = b.BillingHeaderId,
                    BillNo = b.BillNo,
                    BillDate = b.BillDate,
                    BillDueDate = b.BillDueDate,
                    TotalBillAmount = b.TotalBillAmount,
                    TotalPayableAmount = b.TotalPayableAmount,
                    TotalConsumtionUnit = b.TotalConsumtionUnit,
                    ConsumerId = b.ConsumerId,
                    ConsumerName = b.Consumer != null ? b.Consumer.Fullname : string.Empty,
                    ConsumerAddress = b.Consumer != null && b.Consumer.Person != null ? b.Consumer.Person.FullAddress : string.Empty,
                    ConsumerNo = b.Consumer != null ? b.Consumer.ConsumerNo : string.Empty,
                    DivisionId = b.DivisionId,
                    SubDivisionId = b.SubDivisionId,
                    AdminHierarchyId = b.AdminHierarchyId,
                    BillingGroupId = b.BillingGroupId,
                    TotalRebateAmount = b.TotalRebateAmount,
                    TotalTaxAmount = b.TotalTaxAmount,
                    TotalSubsidyAmount = b.TotalSubsidyAmount,
                    YearMonth = b.YearMonth,
                    CreditBalence = b.Consumer != null ? b.Consumer.CreditBalence : 0,
                    ArrearAmount = b.ArrearAmount ?? 0,
                    Initialmeterunits = b.Consumer != null ? b.Consumer.Initialmeterunits : 0,
                    PhoneNumber = b.Consumer != null && b.Consumer.Person != null ? b.Consumer.Person.MobileNo : string.Empty,
                    BillingPostCode = b.Consumer != null && b.Consumer.Person != null ? b.Consumer.Person.PostalCode : string.Empty
                })
                .ToListAsync();

            return billingHeaders;
        }

        public async Task<BillingHeaderViewModelv2?> GetBillingHeadersDetailAsync(long billId)
        {
            return await _context.BillingHeaders
                .AsNoTracking()
                .Where(b => b.BillNo == billId)
                .Select(b => new BillingHeaderViewModelv2
                {
                    BillingHeaderId = b.BillingHeaderId,
                    BillNo = b.BillNo,
                    BillDate = b.BillDate,
                    BillDueDate = b.BillDueDate,
                    TotalBillAmount = b.TotalBillAmount,
                    TotalPayableAmount = b.TotalPayableAmount,
                    TotalConsumtionUnit = b.TotalConsumtionUnit,
                    ConsumerId = b.ConsumerId,
                    ConsumerName = b.Consumer!.Fullname ?? string.Empty,
                    ConsumerAddress = b.Consumer.Person!.FullAddress ?? string.Empty,
                    ConsumerNo = b.Consumer!.ConsumerNo ?? string.Empty,
                    DivisionId = b.DivisionId,
                    SubDivisionId = b.SubDivisionId,
                    AdminHierarchyId = b.AdminHierarchyId,
                    BillingGroupId = b.BillingGroupId,
                    BillingDetails = b.BillingDetails
                        .Select(d => new BillingDetailViewModelv2
                        {
                            TariffComponentShortDesc = d.TariffComponent!.TariffComponentShortDesc ?? string.Empty,
                            UnitConsume = d.UnitConsume,
                            TotalPrice = d.TotalPrice
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Dictionary<long, List<BillingDetailViewModelv2>>> GetBillingDetailBulkAsync(List<long> headerIds)
        {
            var result = await _context.BillingDetails
                .AsNoTracking()
                .Where(a => headerIds.Contains(a.BillHeaderId))
                .Select(a => new
                {
                    a.BillingDetailId,
                    a.BillHeaderId,
                    a.UnitConsume,
                    a.TotalPrice,
                    TariffComponentShortDesc = a.TariffComponent != null
                        ? a.TariffComponent.TariffComponentShortDesc
                        : null,
                    a.UnitPercent,
                    a.SlabType,
                    TariffComponentCategoryId = a.TariffComponent != null
                        ? a.TariffComponent.CategoryTypeId
                        : (int?)null
                })
                .OrderBy(x => x.TariffComponentCategoryId)
                .ToListAsync();

            var dictionary = new Dictionary<long, List<BillingDetailViewModelv2>>(capacity: result.Count);

            foreach (var x in result)
            {
                if (!dictionary.TryGetValue(x.BillHeaderId, out var list))
                {
                    list = new List<BillingDetailViewModelv2>();
                    dictionary[x.BillHeaderId] = list;
                }

                list.Add(new BillingDetailViewModelv2
                {
                    BillingDetailId = x.BillingDetailId,
                    UnitConsume = x.SlabType == RateSlabType.PX.ToString() ? null : x.UnitConsume,
                    TotalPrice = x.TotalPrice,
                    TariffComponentCategoryId = x.TariffComponentCategoryId,
                    TariffComponentShortDesc = x.SlabType == RateSlabType.PX.ToString() ? $"{x.TariffComponentShortDesc}({x.UnitPercent}%)" : x.TariffComponentShortDesc
                });
            }

            return dictionary;
        }

        public async Task<bool> UpdateBillingHeadersBulk(List<BillingHeaderViewModelv3> lstheaderViewModel)
        {
            if (lstheaderViewModel == null || lstheaderViewModel.Count == 0)
                return false;

            const int batchSize = 1000;

            var batches = lstheaderViewModel
                .Select((x, i) => new { x, i })
                .GroupBy(g => g.i / batchSize)
                .Select(g => g.Select(y => y.x).ToList())
                .ToList();

            foreach (var batch in batches)
            {
                var ids = batch.Select(x => x.BillingHeaderId).ToList();

                // Load only the headers we need
                var headers = await _context.BillingHeaders
                    .Where(b => ids.Contains(b.BillingHeaderId))
                    .AsNoTracking()
                    .ToListAsync();

                foreach (var header in headers)
                {
                    var update = batch.First(x => x.BillingHeaderId == header.BillingHeaderId);
                    header.ReceiptFileName = update.ReceiptFileName ?? header.ReceiptFileName;
                    header.ReceiptFilePath = update.ReceiptFilePath ?? header.ReceiptFilePath;
                    header.IndividualPrintDate = update.IndividualPrintDate ?? header.IndividualPrintDate;
                    header.BulkPrintDate = update.BulkPrintDate ?? header.BulkPrintDate;
                }

                // Attach and save batch
                _context.BillingHeaders.UpdateRange(headers);
                await _context.SaveChangesAsync();

                // Detach to free memory
                foreach (var header in headers)
                    _context.Entry(header).State = EntityState.Detached;
            }
            return true;
        }

        /// <summary>
        /// Method for getting pending months for bill generation By Consumer No
        /// </summary>
        /// <param name="yearId"></param>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByConsumerNo(int yearId, string consumerNo)
        {
            var _bill_generated_months = await (from bh in _context.BillingHeaders
                                                join c in _context.Consumers on bh.ConsumerId equals c.Consumerid
                                                join fd in _context.FinancialYearDetails on bh.FinyearDetailId equals fd.Id
                                                where bh.FinyearId == yearId && c.ConsumerNo == consumerNo
                                                select new { bh.FinyearDetailId, fd.Enddate }).ToListAsync();

            var maxEndDate = _bill_generated_months.Any() ? _bill_generated_months.Max(x => x.Enddate) : (DateTime?)null;
            var finyearDetailIds = _bill_generated_months.Select(x => x.FinyearDetailId).ToList();

            var pending_months = await (from fd in _context.FinancialYearDetails
                                        where fd.Finyearid == yearId
                                            && !finyearDetailIds.Contains(fd.Id)
                                            && (maxEndDate == null || fd.Startdate > maxEndDate)
                                        orderby fd.Monthno
                                        select new FinancialYearDetailViewModel
                                        {
                                            Id = fd.Id,
                                            Finyearid = fd.Finyearid,
                                            Monthname = fd.Monthname,
                                            Monthcode = fd.Monthcode,
                                            Startdate = fd.Startdate,
                                            Enddate = fd.Enddate,
                                            Monthno = fd.Monthno
                                        }).ToListAsync();
            return pending_months;
        }

        /// <summary>
        /// Method for getting pending months for bill generation By Meter No
        /// </summary>
        /// <param name="yearId"></param>
        /// <param name="meterNo"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<FinancialYearDetailViewModel>> GetPendngFinyearMonthsByMeterNo(int yearId, string meterNo)
        {
            var _consumer_ids = await (from cwm in _context.ConsumerWiseMeters
                                       where cwm.MeterNo == meterNo
                                       select cwm.ConsumerId).ToListAsync();

            var _bill_generated_months = await (from bh in _context.BillingHeaders
                                                where bh.FinyearId == yearId && _consumer_ids.Contains(bh.ConsumerId)
                                                select bh.FinyearDetailId).ToListAsync();

            var pending_months = await (from fd in _context.FinancialYearDetails
                                        where fd.Finyearid == yearId && !_bill_generated_months.Contains(fd.Id)
                                        orderby fd.Monthno
                                        select new FinancialYearDetailViewModel
                                        {
                                            Id = fd.Id,
                                            Finyearid = fd.Finyearid,
                                            Monthname = fd.Monthname,
                                            Monthcode = fd.Monthcode,
                                            Startdate = fd.Startdate,
                                            Enddate = fd.Enddate,
                                            Monthno = fd.Monthno
                                        }).ToListAsync();
            return pending_months;
        }

        /// <summary>
        /// Method for getting consumer due bill details
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerDueBillDetailsViewModel?> GetConsumerDueBillDetails(string consumerNo)
        {
            var result = await (from bh in _context.BillingHeaders.AsNoTracking()
                                join c in _context.Consumers.AsNoTracking() on bh.ConsumerId equals c.Consumerid
                                join pc in _context.Paymentcollections.AsNoTracking() on bh.BillingHeaderId equals pc.BillingHeaderId into pcg
                                from pc in pcg.DefaultIfEmpty()
                                where c.ConsumerNo == consumerNo
                                      && !string.Equals(bh.BillStatus, "canceled", StringComparison.OrdinalIgnoreCase)
                                      && !bh.IsCancel
                                orderby bh.BillDate descending
                                select new ConsumerDueBillDetailsViewModel
                                {
                                    BillingHeaderId = bh.BillingHeaderId,
                                    BillNo = bh.BillNo,
                                    BillDate = bh.BillDate,
                                    TotalPayableAmount = bh.CurrentDueAmount,
                                    PaidAmount = pc != null ? pc.Paidamount : 0m,
                                    DueAmount = (bh.CurrentDueAmount) - (pc != null ? pc.Paidamount : 0m)
                                }).FirstOrDefaultAsync();

            return result;
        }

        /// <summary>
        /// Method for getting consumer bill generation summary
        /// </summary>
        /// <param name="billSummaryInfoSearchparam"></param>
        /// <returns></returns>
        public async Task<(List<ConsumerBillGenerationSummaryViewModel>, int)> GetConsumerBillGenerationSummary(BillSummaryInfoSearchparam billSummaryInfoSearchparam)
        {
            var _grouped = await (from lw in _context.LocationWiseProcessSummaries.AsNoTracking()
                                  join bg in _context.Billinggroups.AsNoTracking()
                                      on lw.BillingGroupId equals bg.Billinggroupid
                                  where lw.FinyearId == billSummaryInfoSearchparam.FinYearId
                                        && lw.FinyearDetailId == billSummaryInfoSearchparam.FinyearDetailid
                                        && lw.AdminHierarchyId == billSummaryInfoSearchparam.AdminHierarchyId
                                  group lw by new
                                  {
                                      lw.BillingGroupId,
                                      bg.Billinggrouplongdesc,
                                      bg.Billinggroupsyscode
                                  } into g
                                  orderby g.Key.Billinggrouplongdesc
                                  select new
                                  {
                                      BillingGroupId = g.Key.BillingGroupId,
                                      BillingGroupDesc = g.Key.Billinggrouplongdesc,
                                      BillingGroupSysCode = g.Key.Billinggroupsyscode,
                                      TotalConsumer = g.Sum(x => x.ActiveConsumerCount),
                                      TotalDisconnectConsumer = g.Sum(x => x.PermDisconnetConsumerCount),
                                      TotalToBeBilledConsumer = g.Sum(x => x.ActiveConsumerCount),
                                      TotalReadingReceived = g.Sum(x => x.TotalReadingReceiveCount),
                                      TotalValidMeterReading = g.Sum(x => x.TotalValidReadingCount),
                                      TotalInvalidMeterReading = g.Sum(x => x.TotalInValidReadingCount),
                                      TotalBilledConsumer = g.Sum(x => x.TotalBilledConsumerCount),
                                      TotalUnBilledConsumer = g.Sum(x => x.TotalUnBilledCounsumerCount)
                                  }).ToListAsync();

            // Map aggregated values into view models (convert sums to view model types)
            var _billData = _grouped.Select(x => new ConsumerBillGenerationSummaryViewModel
            {
                BillingGroupId = x.BillingGroupId,
                BillingGroupDesc = x.BillingGroupDesc ?? string.Empty,
                BillingGroupSysCode = x.BillingGroupSysCode ?? string.Empty,
                TotalConsumer = (int)x.TotalConsumer,
                TotalDisconnectConsumer = (int)x.TotalDisconnectConsumer,
                TotalToBeBilledConsumer = (int)x.TotalToBeBilledConsumer,
                TotalReadingReceived = (int)x.TotalReadingReceived,
                TotalValidMeterReading = (int)x.TotalValidMeterReading,
                TotalInvalidMeterReading = (int)x.TotalInvalidMeterReading,
                TotalBilledConsumer = (int)x.TotalBilledConsumer,
                TotalUnBilledConsumer = (int)x.TotalUnBilledConsumer
            }).ToList();

            int total = _billData.Count();
            _billData = _genericMethodUtility.UsePagingSortingInData(_billData, billSummaryInfoSearchparam.PageNo, billSummaryInfoSearchparam.PageSize, billSummaryInfoSearchparam.OrderByColumn, billSummaryInfoSearchparam.OrderBy);
            var result = _billData.ToList();

            return (result, total);
        }

        public async Task<long> GetMaxBillNo(CancellationToken cancellationToken)
        {
            return await _context.BillingHeaders
                                   .AsNoTracking()
                                   .MaxAsync(x => (long?)x.BillNo, cancellationToken)
                                   .ConfigureAwait(false) ?? 0L;
        }

        /// <summary>
        /// Method for getting cash desk details by consumer no or bill no
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <param name="billNo"></param>
        /// <returns></returns>
        public async Task<CashDeskDetailsViewModel?> GetCashDeskDetailsByConsumerNo(string? consumerNo, string? billNo)
        {
            var result = await (from c in _context.Consumers.AsNoTracking()
                                join cbs in _context.ConsumerBillingSummaries.AsNoTracking() on c.Consumerid equals cbs.ConsumerId
                                join bh in _context.BillingHeaders.AsNoTracking() on cbs.BillingHeaderId equals bh.BillingHeaderId into bhg
                                from bh in bhg.DefaultIfEmpty()
                                join fd in _context.FinancialYearDetails.AsNoTracking() on bh.FinyearDetailId equals fd.Id into fdg
                                from fd in fdg.DefaultIfEmpty()
                                join fy in _context.FinancialYears.AsNoTracking() on bh.FinyearId equals fy.Id into fyg
                                from fy in fyg.DefaultIfEmpty()
                                join pcd in _context.PaymentcollectionDetails.AsNoTracking() on cbs.PaymentCollectionDetailId equals pcd.Paymentcollectiondetailid into pcdg
                                from pcd in pcdg.DefaultIfEmpty()
                                where (string.IsNullOrEmpty(consumerNo) || c.ConsumerNo == consumerNo)
                                   && (string.IsNullOrEmpty(billNo) || cbs.LastBillNo == billNo)
                                select new CashDeskDetailsViewModel
                                {
                                    ConsumerId = c.Consumerid,
                                    ConsumerNo = c.ConsumerNo,
                                    ConsumerName = c.Fullname,
                                    BillingHeaderId = cbs.BillingHeaderId,
                                    BillNo = cbs.LastBillNo,
                                    BillDate = bh != null ? bh.BillDate : null,
                                    BillDueDate = bh != null ? bh.BillDueDate : null,
                                    BillAmount = bh != null ? bh.TotalPayableAmount : null,
                                    ArrearAmount = bh != null ? bh.ArrearAmount : null,
                                    RebateAmount = bh != null ? bh.TotalRebateAmount : null,
                                    PaymentCollectionDetailid = cbs.PaymentCollectionDetailId,
                                    LastPaidAmount = cbs.LastPaidAmount,
                                    LastPaymentDate = cbs.LastPaymentDate,
                                    NetPayableAmount = cbs.DueAmount,
                                    BillMonth = fd != null && fy != null ? fd.Monthname + "-" + fy.Finyearname : null,
                                    FinyearId = bh != null ? bh.FinyearId : null,
                                    FinyearDetailId = bh != null ? bh.FinyearDetailId : null,
                                    IsAdvanceReceipt = cbs.PaymentCollectionDetailId == null ? true : false,
                                    CreditBalance = cbs.AdvanceAmount * -1,
                                    PaymentMode = pcd != null ? pcd.Paymentmode : null,
                                    IsCleared = pcd.IsCleared
                                }).FirstOrDefaultAsync();

            if (result != null && result.PaymentCollectionDetailid == null)
            {
                var _advanceLastAmount = await _context.ConsumerAdvanceDetails
                                                .AsNoTracking()
                                                .Where(cad => cad.ConsumerId == result.ConsumerId)
                                                .OrderByDescending(cad => cad.PaymentDate)
                                                .FirstOrDefaultAsync();
                if (_advanceLastAmount != null)
                    result.PaymentCollectionDetailid = _advanceLastAmount.Id;
            }

            return result;
        }
     
        public async Task<bool> UpdateBillingHeadersNArearBulk(BillGenerationRequestModel param, List<(List<int> TariffCategoryIds, DateTime DueDate)> tariffs)
        {
            if (param == null) throw new ArgumentNullException(nameof(param));

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await UpdateBillingHeadersBulk(param, tariffs);
                await UpdateBillingArearDetailBulk(param);

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                //_logger.LogError(ex, "Error updating billing headers & arrear details.");
                throw;
            }
        }

        public async Task<List<ConsumerDueBillDetailsViewModel>> GetLastBillInfoByConsumerId(long ConsumerId)
        {
            var query = (from bh in _context.BillingHeaders.AsNoTracking()
                         join bd in _context.BillingDetails.AsNoTracking()
                         on bh.BillingHeaderId equals bd.BillHeaderId
                         where bd.DueAmount > 0
                            && bh.ConsumerId == ConsumerId
                            && bh.BillStatus!.ToLower() != BillStatus.Cancelled.ToString().ToLower()
                            && !bh.IsCancel
                         group bd by new
                         {
                             bh.BillDate,
                             bh.BillingHeaderId,
                             bh.BillNo
                         }
                         into g
                         orderby g.Key.BillDate descending
                         select new ConsumerDueBillDetailsViewModel
                         {
                             BillDate = g.Key.BillDate,
                             BillingHeaderId = g.Key.BillingHeaderId,
                             BillNo = g.Key.BillNo,
                             DueAmount = g.Sum(x => x.DueAmount)
                         });
            //string sql = query.ToQueryString();
            var result = await query.ToListAsync().ConfigureAwait(false);
            return result!;
        }

        #region Private Method 

        private async Task<bool> UpdateBillingHeadersBulk(BillGenerationRequestModel param, List<(List<int> TariffCategoryIds, DateTime DueDate)> tariffs)
        {
            if (param == null) throw new ArgumentNullException(nameof(param));

            int totalRows = 0;

            if (!tariffs.Any())
                return false;

            var billDate = DateTime.UtcNow.Date;

            // 5️⃣ Execute bulk updates per group
            foreach (var group in tariffs)
            {
                var tariffIds = group.TariffCategoryIds;
                var dueDate = group.DueDate;

                var rows = await _context.BillingHeaders
                    .Where(b =>
                        tariffIds.Contains(b.TariffCategoryId) &&
                        b.BillingGroupId == param.BillGroupId &&
                        b.FinyearId == param.FinYearId &&
                        b.FinyearDetailId == param.FinYearDetailId &&
                        b.AdminHierarchyId == param.AdminHierarchyId &&
                        b.BillStatus != null && b.BillStatus.Trim().ToLower() == BillStatus.Validated.ToString().ToLower() &&
                        !b.IsCancel
                    )
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(b => b.BillDate, billDate)
                        .SetProperty(b => b.BillDueDate, dueDate)
                    );

                totalRows += rows;
            }

            return totalRows > 0;
        }
        private async Task<bool> UpdateBillingArearDetailBulk(BillGenerationRequestModel param)
        {
            if (param == null) throw new ArgumentNullException(nameof(param));

            // Subquery of header IDs matching the parameter
            var headerIdsQuery = _context.BillingHeaders
                .Where(b =>
                    b.BillingGroupId == param.BillGroupId &&
                    b.FinyearId == param.FinYearId &&
                    b.FinyearDetailId == param.FinYearDetailId &&
                    b.AdminHierarchyId == param.AdminHierarchyId &&
                    b.BillStatus == BillStatus.Validated.ToString() &&
                    !b.IsCancel
                )
                .Select(b => b.BillingHeaderId);

            // Update BillingAreaDetails based on header IDs
            var rows = await _context.BillingArrearDetails
                .Where(d => headerIdsQuery.Contains(d.BillHeaderId))
                .ExecuteUpdateAsync(d => d
                    .SetProperty(x => x.BillDate, x => DateTime.UtcNow)
                );

            return rows > 0;
        }

        #endregion
    }
}
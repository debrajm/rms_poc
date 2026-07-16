using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class PaymentProcessEngineRepository : IPaymentProcessEngineRepository
    {
        private readonly EsaysoftRmsContext _context;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IFinancialYearRepository _financialYearRepository;
        public PaymentProcessEngineRepository(EsaysoftRmsContext context,
                                       IGeneticDataProcessService geneticDataProcessService,
                                       IFinancialYearRepository financialYearRepository)
        {
            _context = context;
            _genericMethodUtility = geneticDataProcessService;
            _financialYearRepository = financialYearRepository;
        }
        public async Task<FinancialYearDetailViewModel> GetFinYearDetailsAsync(DateTime current_date, CancellationToken cancellationToken = default)
        {
            var finYrDetails = await (from fyd in _context.FinancialYearDetails
                                      join fy in _context.FinancialYears on fyd.Finyearid equals fy.Id
                                      where fyd.Enddate >= current_date && fyd.Startdate <= current_date
                                      select new FinancialYearDetailViewModel
                                      {
                                          Finyearid = fyd.Finyearid,
                                          Id = fyd.Id,
                                          Monthname = fyd.Monthname,
                                          Startdate = fyd.Startdate,
                                          Enddate = fyd.Enddate,
                                          Finyearname = fy.Finyearname
                                      }).AsNoTracking()
                                        .FirstOrDefaultAsync(cancellationToken)
                                        .ConfigureAwait(false);
            return finYrDetails;
        }

        public async Task<List<PaymentCollectionDetailsViewModel>> GetAllPaymentCollectionAsync(DateTime current_date, CancellationToken cancellationToken = default)
        {
            var paymentCollections = await (from pcd in _context.PaymentcollectionDetails
                                            join pc in _context.Paymentcollections on pcd.Paymentcollectionid equals pc.Paymentcollectionid
                                            join c in _context.Consumers on pc.Consumerid equals c.Consumerid
                                            where pcd.Paymentcollectiondate.Date < current_date
                                                  && pcd.IsProcessed == false
                                                  && c.IsActive && !c.IsDeleted
                                                  && pcd.IsCleared == true
                                            select new PaymentCollectionDetailsViewModel
                                            {
                                                Paymentcollectionid = pcd.Paymentcollectionid,
                                                Paymentcollectiondate = pcd.Paymentcollectiondate,
                                                Payableamount = pcd.Payableamount,
                                                Paidamount = pcd.Paidamount,
                                                Dueamount = pcd.Dueamount,
                                                Isprocessed = pcd.IsProcessed,
                                                Paymentcollectiondetailid = pcd.Paymentcollectiondetailid,
                                                Consumerid = pc.Consumerid,
                                                Billrefid = pc.Billrefid,
                                                Billinggroupid = pc.Billinggroupid,
                                                ConsumerCredit = c.CreditBalence,
                                                BillingHeaderId = pcd.BillingHeaderId
                                            }).AsNoTracking()
                                              .ToListAsync(cancellationToken)
                                              .ConfigureAwait(false);
            return paymentCollections;
        }

        public async Task<List<BillingHdrDetailsViewModel>> GetAllBillingDetailsAsync(List<long?> billIds, CancellationToken cancellationToken = default)
        {
            // only validated billing details are relevant to payment allocations
            var billingDetails = await (from bd in _context.BillingDetails
                                        join bh in _context.BillingHeaders on bd.BillNo equals bh.BillNo
                                        where bh.BillStatus == BillStatus.Validated.ToString()
                                              && billIds.Contains(bd.BillHeaderId)
                                              && bd.DueAmount > 0
                                        select new BillingHdrDetailsViewModel
                                        {
                                            BillNo = bd.BillNo,
                                            BillingHeaderId = bd.BillHeaderId,
                                            TariffCategoryId = bd.TariffCategoryId,
                                            TariffComponentId = (int)bd.TariffComponentId!,
                                            TotalPrice = bd.TotalPrice,
                                            DueAmount = bd.DueAmount,
                                            TotalSubsidyAmount = bh.TotalSubsidyAmount
                                        }).AsNoTracking()
                                    .ToListAsync(cancellationToken)
                                    .ConfigureAwait(false);
            return billingDetails;
        }

        public async Task<List<PaymentPrecedenceViewModel>> GetAllPaymentPrecedenceAsync(List<int> categories, CancellationToken cancellationToken = default)
        {
            var precedences = await (from pp in _context.Paymentprecedences
                                     where categories.Contains(pp.Tariffcategoryid)
                                     orderby pp.Precedenceno
                                     select new PaymentPrecedenceViewModel
                                     {
                                         TariffCategoryId = pp.Tariffcategoryid,
                                         TariffComponentId = pp.Tariffcomponentid,
                                         PrecedenceOrder = pp.Precedenceno
                                     }).AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
            return precedences;
        }

        public async Task InsertDailyProcessAsync(List<Monthlypaymentprocess> monthlyInserts,
                                                  List<(long BillNo, long TariffComponentId, decimal NewDue)> billingUpdates,
                                                  List<long> paymentCollectionDetailIds, int batchSize,
                                                  CancellationToken cancellationToken = default)
        {
            // quick no-op
            if ((monthlyInserts == null || monthlyInserts.Count == 0)
                && (billingUpdates == null || billingUpdates.Count == 0)
                && (paymentCollectionDetailIds == null || paymentCollectionDetailIds.Count == 0))
            {
                return;
            }

            // deduplicate updates: keep last newDue for each (BillNo, TariffComponentId)
            var groupedUpdates = billingUpdates
                .GroupBy(u => (u.BillNo, u.TariffComponentId))
                .Select(g => g.Last())
                .ToList();

            // Use transaction for the whole batch
            using var tx = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                // 1) Bulk insert monthly processes and their details using EFCore.BulkExtensions
                if (monthlyInserts != null && monthlyInserts.Count > 0)
                {
                    var bulkConfig = new BulkConfig
                    {
                        IncludeGraph = true,
                        SetOutputIdentity = true,
                        BatchSize = Math.Min(20000, Math.Max(batchSize, monthlyInserts.Count / 4))
                    };
                    await _context.BulkInsertAsync(monthlyInserts, bulkConfig, null, null, cancellationToken).ConfigureAwait(false);
                }

                // 2) Update BillingDetails due amounts.
                // Strategy: fetch affected BillingDetail primary keys and perform bulk update by PK (safer than generated SQL).
                if (groupedUpdates.Count > 0)
                {
                    // Prepare keys to fetch BillingDetailIds
                    var billNoList = groupedUpdates.Select(u => u.BillNo).Distinct().ToList();
                    var compIdList = groupedUpdates.Select(u => u.TariffComponentId).Distinct().ToList();

                    // Load matching BillingDetail rows (only the ones we are updating)
                    var bdList = await _context.BillingDetails
                        .Where(b => billNoList.Contains(b.BillNo ?? 0) && compIdList.Contains(b.TariffComponentId ?? 0))
                        .AsTracking()
                        .ToListAsync(cancellationToken).ConfigureAwait(false);

                    if (bdList.Count > 0)
                    {
                        // Map new due values to the entities
                        var map = groupedUpdates.ToDictionary(u => (u.BillNo, u.TariffComponentId), u => u.NewDue);
                        foreach (var bd in bdList)
                        {
                            var key = (bd.BillNo, bd.TariffComponentId ?? 0L);
                            if (map.TryGetValue(((long BillNo, long TariffComponentId))key, out var newDue))
                            {
                                bd.DueAmount = newDue;
                            }
                        }

                        // Bulk update by primary key (EFCore.BulkExtensions)
                        var bulkUpdateConfig = new BulkConfig { BatchSize = batchSize };
                        await _context.BulkUpdateAsync(bdList, bulkUpdateConfig, null, null, cancellationToken).ConfigureAwait(false);
                    }
                }

                // 3) Mark PaymentcollectionDetails as processed using batched IN updates
                if (paymentCollectionDetailIds != null && paymentCollectionDetailIds.Count > 0)
                {
                    var distinctIds = paymentCollectionDetailIds.Distinct().ToList();
                    const int chunk = 1000;
                    var status = PaymentCollectionStatus.PaymentProcessed.ToString();

                    for (int i = 0; i < distinctIds.Count; i += chunk)
                    {
                        var slice = distinctIds.Skip(i).Take(chunk).ToList();
                        // Parameterization for IN-list is not supported directly; numbers are internal IDs so safe to inline.
                        var inline = string.Join(",", slice);
                        var sql = $@"
                        UPDATE trans.payment_collection_detail
                        SET Is_Processed = true,
                            Payment_collection_status = '{status}'
                        WHERE Payment_collection_id IN ({inline}) AND Is_Processed = false;";
                        await _context.Database.ExecuteSqlRawAsync(sql, cancellationToken).ConfigureAwait(false);
                    }
                }

                await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken).ConfigureAwait(false);
                throw;
            }
        }

        public async Task<List<BillingArrearDetailViewModel>> GetArrearAmountsAsync(List<long?> billIds, CancellationToken cancellationToken = default)
        {
            var billingArrearDetails = await (from ad in _context.BillingArrearDetails
                                              where billIds.Contains(ad.BillHeaderId)
                                              select new BillingArrearDetailViewModel
                                              {
                                                  BillHeaderId = ad.BillHeaderId,
                                                  ArrearAmount = ad.ArrearAmount,
                                                  BillNo = ad.BillNo,
                                                  ArrearBillHeaderId = ad.ArrearBillHeaderId,
                                                  ArrearBillNo = ad.ArrearBillNo,
                                                  BillDate = ad.BillDate
                                              }).AsNoTracking()
                                                .ToListAsync(cancellationToken)
                                                .ConfigureAwait(false);
            
            return billingArrearDetails;
        }
    }
}

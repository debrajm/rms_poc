using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class BillingEngineRepository : IBillingEngineRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        private readonly IFinancialYearRepository _financialYearRepository;
        public BillingEngineRepository(EsaysoftRmsContext dbContext,
                                       IGeneticDataProcessService geneticDataProcessService,
                                       IFinancialYearRepository financialYearRepository)
        {
            _dbContext = dbContext;
            _genericMethodUtility = geneticDataProcessService;
            _financialYearRepository = financialYearRepository;
        }
        public async Task<List<Rateslabdetail>> GetAllActiveRateSlabDetailsAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Rateslabdetails
                .Where(r => r.IsActive && !r.IsDeleted)
                .AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        }
        public async Task<List<Tariffcomponentcategoryrateslab>> GetTariffComponentCategoryRateSlabsAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Tariffcomponentcategoryrateslabs.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        }
        public async Task<List<Lookup>> GetAllLookupAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Lookups.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        }
        public async Task<List<TariffRebateVM>> GetAllTariffRebatesAsync(CancellationToken cancellationToken)
        {
            var result = await (from rm in _dbContext.RebateTariffPlanMappings.AsNoTracking()
                                join r in _dbContext.RebateMasters.AsNoTracking() on rm.RebateId equals r.RebateMasterId
                                select new TariffRebateVM
                                {
                                    TariffCategoryId = rm.TariffCategoryId,
                                    RebateId = rm.RebateId,
                                    RebateValue = r.RebateValue,
                                    RebateCalculationType = r.RebateCalculationType,
                                    RebateType = r.RebateType,
                                    StartMonth = rm.RebateStartMonthId,
                                    EndMonth = rm.RebateEndMonthId
                                }).ToListAsync(cancellationToken).ConfigureAwait(false);
            return result;
        }
        public async Task<List<RebateTariffMappingVM>> GetAllComponentRebateAsync(int monthId, CancellationToken cancellationToken)
        {
            var result = await (from rm in _dbContext.RebateTariffMappings.AsNoTracking()
                                join r in _dbContext.RebateMasters.AsNoTracking() on rm.RebateId equals r.RebateMasterId
                                where r.RebateType == (int)RebateType.Rebate
                                     && rm.RebateStartMonthId <= monthId
                                     && rm.RebateEndMonthId >= monthId
                                select new RebateTariffMappingVM
                                {
                                    RebateId = rm.RebateId,
                                    RebateValue = r.RebateValue,
                                    RebateCalculationTypeId = r.RebateCalculationType,
                                    TariffComponentId = rm.TariffComponentId,
                                    TariffCategoryId = rm.TariffCategoryId
                                }).ToListAsync(cancellationToken)
                                .ConfigureAwait(false);
            return result;
        }
        public async Task<List<Meterreading>> GetAllMeterReadingAsync(int monthId, int yearId, CancellationToken cancellationToken)
        {
            return await _dbContext.Meterreadings
                         .Where(m => m.Servicetype == ServiceType.GAS.ToString()
                          && m.Validationstatus == (int)MeterValidationTypeEnum.Valid
                          && m.Finyeardetailid == monthId && m.Finyearid == yearId)
                         .AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        }
        public async Task<List<ConsumerUnitDto>> GetAllConsumerUnitsAsync(int monthId, int yearId, int adminHierarchyId, int billGroupId, int consumerId, CancellationToken cancellationToken)
        {
            var currentMonthInfo = await _financialYearRepository.GetFinancialYearinfo(yearId, monthId, cancellationToken);
            var billingStartDate = currentMonthInfo.Startdate.Date;
            var billingEndDate = currentMonthInfo.Enddate.Date.AddDays(1);
            var result = new List<ConsumerUnitDto>();

            var query = from con in _dbContext.Consumers.AsNoTracking()
                        join m in _dbContext.Meters.AsNoTracking()
                           on con.Meterid equals m.Meterid
                        join mr in _dbContext.Meterreadings.AsNoTracking()
                           .Where(mr => mr.Validationstatus == (int)MeterValidationTypeEnum.Valid
                                       && mr.Finyeardetailid == monthId
                                       && mr.Finyearid == yearId)
                           on m.Meterid equals mr.Meterid into mrj
                        from mr in mrj.DefaultIfEmpty()
                        join cs in _dbContext.ConsumerSupplyInfos.AsNoTracking()
                              on con.Consumerid equals cs.ConsumerId
                        where
                              // Common filters
                              con.Adminhierarchyid == adminHierarchyId
                              && con.Billinggroupid == billGroupId
                              && con.IsActive == true
                              && m.IsActive == true
                              && cs.IsActive == true
                              && cs.ServiceStartDate.Date <= billingStartDate
                              // ============================
                              // BILLING STATUS CONDITIONS
                              // ============================
                              &&
                              (
                                  // ACTIVE → Always bill (with meter reading)
                                  (con.ConsumerStatus == (int)ConsumerStatusEnum.Active
                                       && mr != null && mr.Meterconsumeunits > 0)

                                   ||

                                   // TD (Temporarily Disconnected)
                                   //Case A: TD within billing month → bill with meter reading
                                   (con.ConsumerStatus == (int)ConsumerStatusEnum.TemporarilyDisconnected
                                        && con.StatusChangeDate.HasValue
                                        && con.StatusChangeDate!.Value.Date >= billingStartDate
                                        && con.StatusChangeDate!.Value.Date < billingEndDate
                                        && mr != null
                                        && mr.Meterconsumeunits > 0)
                                   ||

                                   //Case B: TD before billing month
                                   //(Fixed charges calculation)
                                   (con.ConsumerStatus == (int)ConsumerStatusEnum.TemporarilyDisconnected
                                        && con.StatusChangeDate.HasValue
                                        && con.StatusChangeDate!.Value.Date < billingStartDate
                                        && (mr == null || mr.Meterconsumeunits == 0))
                                   ||
                                   (con.ConsumerStatus == (int)ConsumerStatusEnum.PermanentlyDisconnected
                                       && con.StatusChangeDate.HasValue
                                       && con.StatusChangeDate!.Value.Date >= billingStartDate
                                       && con.StatusChangeDate!.Value.Date < billingEndDate
                                       && mr != null
                                       && mr.Meterconsumeunits > 0)
                               )
                        select new ConsumerUnitDto
                        {
                            ConsumerId = con.Consumerid,
                            MeterId = m.Meterid,
                            CorrectionFactor = mr == null ? 0 : mr.cf,
                            ServiceType = mr.Servicetype ?? string.Empty,
                            ValidationStatus = mr.Validationstatus ?? 0,
                            ConsumerStatus = con == null ? 0 : con.ConsumerStatus,
                            ServiceStartDate = cs.ServiceStartDate,
                            StatusChangeDate = con.StatusChangeDate,
                            // Meter reading applies ONLY for ACTIVE / TD-within-month / PD-within-month
                            ConsumeUnit = (mr != null && mr.Meterconsumeunits > 0)
                                             ? mr.Meterconsumeunits.Value : 0
                        };

            result = await query.ToListAsync(cancellationToken).ConfigureAwait(false);

            if (consumerId > 0)
            {
                result = (result?.Where(x => x.ConsumerId == consumerId).ToList());
            }

            return result!;
        }
        public async Task<HashSet<long>> GetAllExistingBillConsumersAsync(int monthId, int yearId, CancellationToken cancellationToken)
        {
            return (await _dbContext.BillingHeaders
                        .Where(b => b.FinyearId == yearId
                                && b.FinyearDetailId == monthId
                                && b.BillStatus != BillStatus.Cancelled.ToString())
                        .AsNoTracking()
                        .Select(b => b.ConsumerId)
                        .ToListAsync(cancellationToken)
                        .ConfigureAwait(false))
                        .ToHashSet();
        }
        public async Task<Dictionary<long, decimal>> GetAllArearsAsync(int monthId, int yearId, CancellationToken cancellationToken)
        {
            return await _dbContext.ConsumerBillingSummaries
                        .Where(p => p.DueAmount > 0)
                        .AsNoTracking()
                        .GroupBy(x => x.ConsumerId)
                        .ToDictionaryAsync(g => g.Key, g => g.Select(x => x.DueAmount)
                        .FirstOrDefault() ?? 0, cancellationToken)
                        .ConfigureAwait(false);

        }
        public async Task<Dictionary<long, decimal>> GetAllAdvanceAmountsAsync(int monthId, int yearId, CancellationToken cancellationToken)
        {
            return await _dbContext.ConsumerBillingSummaries
                        .Where(p => p.AdvanceAmount > 0)
                        .AsNoTracking()
                        .GroupBy(x => x.ConsumerId)
                        .ToDictionaryAsync(g => g.Key, g => g.Select(x => x.AdvanceAmount)
                        .FirstOrDefault() ?? 0, cancellationToken)
                        .ConfigureAwait(false);
        }

        public async Task<Dictionary<long?, int?>> GetAllConsumersTariff(CancellationToken cancellationToken)
        {
            var result = await _dbContext.Consumertariffcategorysupplytypes
                             .AsNoTracking()
                             .Select(ct => new { ct.Consumerid, ct.Tariffcategoryid })
                             .ToListAsync(cancellationToken)
                             .ConfigureAwait(false);

            return result.GroupBy(x => x.Consumerid)
                        .ToDictionary(g => g.Key, g => g.First().Tariffcategoryid);
        }
        public async Task<List<RateChartModelViewModel>> GetAllRateChartsAsync(CancellationToken cancellationToken)
        {
            var result = await (from tcc in _dbContext.Tariffcategorytariffcomponents.AsNoTracking()
                                join comp in _dbContext.Tariffcomponents.AsNoTracking() on tcc.Tariffcomponentid equals comp.TariffComponentId
                                join prc in _dbContext.Paymentprecedences.AsNoTracking()
                                    on new { tcc.Tariffcategoryid, tcc.Tariffcomponentid }
                                    equals new { prc.Tariffcategoryid, prc.Tariffcomponentid }
                                join tcrs in _dbContext.Tariffcomponentcategoryrateslabs.AsNoTracking()
                                    on new { tcc.Tariffcategoryid, tcc.Tariffcomponentid }
                                    equals new { tcrs.Tariffcategoryid, tcrs.Tariffcomponentid }
                                join slab in _dbContext.Rateslabs.AsNoTracking() on tcrs.Rateslabid equals slab.Rateslabid
                                select new RateChartModelViewModel
                                {
                                    RateCategoryId = tcc.Tariffcategoryid,
                                    RateTypeId = comp.TariffComponentId,
                                    RateSlabId = slab.Rateslabid,
                                    RateSlabType = slab.Rateslabtype,
                                    UomDesc = slab.Uomdesc,
                                    ComponentCategoryTypeId = comp.CategoryTypeId,
                                    IsRebateApplicable = tcc.IsRebateApplicable,
                                    ComponentSequenceId = prc.Precedenceno
                                })
                                .OrderBy(s => s.ComponentSequenceId)
                                .ToListAsync(cancellationToken)
                                .ConfigureAwait(false);
            return result;
        }

        public long GetComponentAsync(int rateSlabId, int tariffCategoryId)
        {
            return _dbContext.Tariffcomponentcategoryrateslabs
                                   .Where(i => i.Rateslabid == rateSlabId && i.Tariffcategoryid == tariffCategoryId)
                                   .AsNoTracking()
                                   .Select(x => x.Tariffcomponentid).FirstOrDefault();
            //.ConfigureAwait(false);
        }
        public decimal? GetUnitPriceAsync(int rateSlabId, long tariffComponentId)
        {
            return _dbContext.Rateslabdetails
                            .Where(i => i.RateSlabId == rateSlabId && i.ComponentId == tariffComponentId)
                            .AsNoTracking()
                            .Select(x => x.UnitPrice)
                            .FirstOrDefault();
            //.ConfigureAwait(false);
        }
        public async Task BulkInsertBillGenerationAsync(List<BillingHeader> headers, int batchSize)
        {
            // Use EFCore.BulkExtensions for batch insert
            // Configure as needed for performance
            var bulkConfig = new BulkConfig
            {
                SetOutputIdentity = true,
                IncludeGraph = true,
                BulkCopyTimeout = 0,
                BatchSize = batchSize,
            };
            await _dbContext.BulkInsertAsync(headers, bulkConfig);
        }
        public async Task<BatchProcessInfo> SaveBatchProcessInfoAsync(int? billGroupId, int? yearId, int? monthId, string utilityType, string fileName, CancellationToken cancellationToken)
        {
            if (yearId == 0 && monthId == 0)
            { // Daily payment process case
                var finYear = await (from fyd in _dbContext.FinancialYearDetails
                                     where fyd.Enddate >= DateTime.UtcNow && fyd.Startdate <= DateTime.UtcNow
                                     select new
                                     {
                                         FinyearId = fyd.Finyearid,
                                         FinyearDetailId = fyd.Id,
                                     }).AsNoTracking()
                                       .FirstOrDefaultAsync(cancellationToken)
                                       .ConfigureAwait(false);
                yearId = finYear?.FinyearId;
                monthId = finYear?.FinyearDetailId;
            }
            var batchInfo = new BatchProcessInfo
            {
                FileName = fileName,
                StartTime = DateTime.UtcNow,
                TotalInserted = 0,
                TotalRecord = 0,
                IsSuccess = false,
                Messages = string.Empty,
                BillingGroupId = billGroupId,
                YearId = yearId,
                MonthId = monthId,
                UtilityType = utilityType,
                IsActive = true
            };
            _dbContext.BatchProcessInfos.Add(batchInfo);
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return batchInfo;
        }
        public async Task<BatchProcessInfo> UpdateBatchProcessInfoAsync(BatchProcessInfo batchInfo, bool isSuccess,
                                                                        long totalInserted, long totalRecord,
                                                                        long elapsedTime, double totalMinutes,
                                                                        string message = null, CancellationToken cancellationToken = default)
        {
            batchInfo.IsSuccess = isSuccess;
            batchInfo.TotalInserted = totalInserted;
            batchInfo.TotalRecord = totalRecord;
            batchInfo.EndTime = DateTime.UtcNow;
            batchInfo.ElapsedTime = elapsedTime;
            batchInfo.Messages = isSuccess ? $"Inserted {totalInserted} bills in {totalMinutes:N2} minutes" : message;
            batchInfo.IsActive = false;

            _dbContext.Update(batchInfo);
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return batchInfo;
        }
        public decimal? GetUnitPercentageAsync(int rateSlabId, long tariffComponentId)
        {
            return _dbContext.Rateslabdetails
                            .Where(i => i.RateSlabId == rateSlabId && i.ComponentId == tariffComponentId)
                            .AsNoTracking()
                            .Select(x => x.UnitPercentage)
                            .FirstOrDefault();
            //.ConfigureAwait(false);
        }

        public async Task<List<TariffCategoryViewModel>> GetAllTariffCategoriesAsync(CancellationToken cancellationToken = default)
        {
            return await (from tc in _dbContext.Tariffcategories.AsNoTracking()
                          where tc.IsActive && !tc.IsDeleted
                          select new TariffCategoryViewModel
                          {
                              Tariffcategoryid = tc.TariffCategoryId,
                              DueDayBasis = tc.DueDateBasis,
                              DueDay = tc.DueDay,
                          }).ToListAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
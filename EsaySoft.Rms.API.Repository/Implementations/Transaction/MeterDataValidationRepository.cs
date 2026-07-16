using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class MeterDataValidationRepository : Repository<Meterreading>, IMeterDataValidationRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        protected readonly IGeneticDataProcessService _genericUtility;

        public MeterDataValidationRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
            _genericUtility = genericUtility;
        }

        public async Task<MeterDataValidationViewModel> GetMeterDataForValidation(int adminHierarchyId, int billingGroupId, int billingCycleId, int finyeardetailid, int finyearid)
        {
            var _meterReadingList = await (from c in _dbContext.Consumers
                                           join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                                           join mr in _dbContext.Meterreadings on c.Meterid equals mr.Meterid
                                           where c.IsActive && c.Adminhierarchyid == adminHierarchyId
                                                   && c.Billinggroupid == billingGroupId && mr.Finyeardetailid == finyeardetailid && mr.Finyearid == finyearid
                                                   && mr.Validationstatus > 0
                                           select new MeterDataValidationStatusViewModel()
                                           {
                                               BillingGroupTitle = bg.Billinggrouplongdesc,
                                               BillingCycleTitle = "",
                                               ConsumerNo = c.ConsumerNo.ToString(),
                                               ConsumerId = c.Consumerid,
                                               MeterId = c.Meterid,
                                               ValidationStatus = (int)(mr.Validationstatus > 0 ? mr.Validationstatus : 0),
                                               ValidationDateTime = new DateTimeOffset(mr.ValidationDate, TimeSpan.Zero).UtcDateTime
                                           }).ToListAsync();

            var _totalMeterCount = await (from c in _dbContext.Consumers
                                          join mr in _dbContext.Meterreadings on c.Meterid equals mr.Meterid
                                          where c.IsActive && c.Adminhierarchyid == adminHierarchyId
                                                  && c.Billinggroupid == billingGroupId
                                                  && mr.Finyeardetailid == finyeardetailid && mr.Finyearid == finyearid
                                          select new
                                          {
                                              c.Meterid
                                          }).CountAsync();

            var billingGroup = await _dbContext.Billinggroups.Where(s => s.Billinggroupid == billingGroupId).FirstOrDefaultAsync();

            var finYr = await (from fy in _dbContext.FinancialYears
                               join fym in _dbContext.FinancialYearDetails on fy.Id equals fym.Finyearid
                               where fy.Id == finyearid && fym.Id == finyeardetailid
                               select new { startdate = fym.Startdate }
                              ).FirstOrDefaultAsync();

            DateTime startDate = new DateTime(finYr.startdate.Year, finYr.startdate.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            var _data = new MeterDataValidationViewModel()
            {
                //TotalMeterCount = _totalMeterCount.Any() ? _totalMeterCount.Count() : 0,
                TotalMeterCount = _totalMeterCount > 0 ? _totalMeterCount : 0,
                Year = finYr.startdate.Year,
                MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(finYr.startdate.Month),
                BillingGroupTitle = billingGroup.Billinggrouplongdesc,
                BillingCycleTitle = "",
                ValidCount = _meterReadingList.Where(s => s.ValidationStatus == (int)MeterValidationTypeEnum.Valid).ToList().Count(),
                AverageCount = _meterReadingList.Where(s => s.ValidationStatus == (int)MeterValidationTypeEnum.Avarage).ToList().Count(),
                WarningCount = _meterReadingList.Where(s => s.ValidationStatus == (int)MeterValidationTypeEnum.Warning).ToList().Count(),
                PendingCount = _meterReadingList.Where(s => s.ValidationStatus == 0).ToList().Count(),
                StartDate = startDate,
                EndDate = endDate,
                ValidationDateTime = _meterReadingList.Any() ? _meterReadingList.Max(x => x.ValidationDateTime) : (DateTime?)null
            };
            return _data;
        }

        public async Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(int adminHierarchyId, int billingGroupId, int billingCycleId, int finyeardetailid, int finyearid, int validationStatusId)
        {
            var _data = await (from c in _dbContext.Consumers
                               join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                               join mr in _dbContext.Meterreadings on c.Meterid equals mr.Meterid
                               where c.IsActive && c.Adminhierarchyid == adminHierarchyId
                                       && c.Billinggroupid == billingGroupId && mr.Finyeardetailid == finyeardetailid && mr.Finyearid == finyearid
                                       && mr.Validationstatus == validationStatusId
                               select new MeterValidateDataViewMode()
                               {
                                   MeterReadingId = mr.Meterreadingid,
                                   ConsumerNo = c.ConsumerNo.ToString(),
                                   ConsumerId = c.Consumerid,
                                   MeterId = c.Meterid,
                                   PastMeterReading = mr.Meterpastreading,
                                   CurrentMeterReading = mr.Metercurrreading,
                                   CurrentConsumedUnit = mr.Meterconsumeunits,
                                   Status = mr.Status,
                                   Mdkva = mr.Mdkva,
                                   MeterReadingDate = mr.Metercurrentreadingddate,
                                   IsAccept = mr.IsAccept ?? false,
                                   IsAssessment = mr.IsAssessment ?? false,
                                   IsModification = mr.IsModification ?? false
                               }).ToListAsync();

            return _data;
        }

        public async Task<List<MeterValidateDataViewMode>> GetMeterDataValidationList(MeterValidationSearchParam searchParam)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;

            var _data = await (from c in _dbContext.Consumers
                               join bg in _dbContext.Billinggroups on c.Billinggroupid equals bg.Billinggroupid
                               join mr in _dbContext.Meterreadings on c.Meterid equals mr.Meterid
                               where c.IsActive && c.Adminhierarchyid == searchParam.AdminHierarchyId
                                       && c.Billinggroupid == searchParam.BillingGroupId && mr.Finyeardetailid == searchParam.finyeardetailid && mr.Finyearid == searchParam.FinYearId
                                       && mr.Validationstatus == searchParam.ValidationStatusId
                               select new MeterValidateDataViewMode()
                               {
                                   MeterReadingId = mr.Meterreadingid,
                                   ConsumerNo = c.ConsumerNo.ToString(),
                                   ConsumerId = c.Consumerid,
                                   MeterId = c.Meterid,
                                   PastMeterReading = mr.Meterpastreading,
                                   CurrentMeterReading = mr.Metercurrreading,
                                   CurrentConsumedUnit = mr.Meterconsumeunits,
                                   Status = mr.Status,
                                   Mdkva = mr.Mdkva,
                                   MeterReadingDate = mr.Metercurrentreadingddate,
                                   IsAccept = mr.IsAccept ?? false,
                                   IsAssessment = mr.IsAssessment ?? false,
                                   IsModification = mr.IsModification ?? false
                               }).ToListAsync();

            if (_data != null && _data.Count > 0)
            {
                if (!string.IsNullOrEmpty(searchParam.SearchColumn))
                {
                    _data = _genericUtility.FilterListData(_data, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
                }
                totalnoRowCnt = _data.Count;
                _data = _genericUtility.UsePagingSortingInData(_data, iPageNo, iPagesize, searchParam.OrderByColumn, searchParam.OrderBy);
                _data.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
            }

            return _data;
        }

        public async Task<IList<Consumer>> GetConsumerList(int adminHierarchyId, int billingGroupId, int billingCycleId, int finyearid, int finyeardetailid)
        {
            IList<Consumer> objConsumer = new List<Consumer>();
            objConsumer = await (from c in _dbContext.Consumers
                                 join mr in _dbContext.Meterreadings on c.Meterid equals mr.Meterid
                                 where c.IsActive && c.Adminhierarchyid == adminHierarchyId
                                         && c.Billinggroupid == billingGroupId
                                         && mr.Finyeardetailid == finyeardetailid && mr.Finyearid == finyearid
                                 select c).ToListAsync();

            return objConsumer;
        }

    }
}

using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class MeterReadingRepository : Repository<Meterreading>, IMeterReadingRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public MeterReadingRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public async Task<List<Consumer>> GetConsumersByMeterIdsAsync(List<string> meterIds)
        {
            return await _dbContext.Consumers
                .Where(c => meterIds.Contains(c.Meterid) || meterIds.Contains(c.Prvconsumerid))
                .ToListAsync();
        }

        public async Task<List<FinancialYear>> GetAllFinancialYearsAsync()
        {
            return await _dbContext.FinancialYears.ToListAsync();
        }

        public async Task<List<FinancialYearDetail>> GetAllFinancialYearDetailsAsync()
        {
            return await _dbContext.FinancialYearDetails.ToListAsync();
        }

        public async Task<Dictionary<string, List<Meterreading>>> GetMeterWiseReadingsAsync(IDictionary<string, List<DateTime>> meterReadingDates)
        {
            var result = new Dictionary<string, List<Meterreading>>(StringComparer.OrdinalIgnoreCase);

            if (meterReadingDates == null || meterReadingDates.Count == 0)
                return result;

            // --- Prepare min/max date per meter
            var meterRanges = meterReadingDates
                .Where(kvp => kvp.Value != null && kvp.Value.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => new
                    {
                        Min = DateTime.SpecifyKind(kvp.Value.Min().Date, DateTimeKind.Utc),
                        Max = DateTime.SpecifyKind(kvp.Value.Max().Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc)
                    }
                );

            if (!meterRanges.Any())
                return result;

            var meterIds = meterRanges.Keys.ToList();

            // --- Load previous 2 readings per meter in one query
            var previousReadingsQuery = _dbContext.Meterreadings
                .Where(m => meterIds.Contains(m.Meterid));

            var allPreviousReadings = await previousReadingsQuery
                .AsNoTracking()
                .ToListAsync();

            // --- Group readings by meter
            var groupedReadings = allPreviousReadings
                .GroupBy(m => m.Meterid, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.OrderBy(r => r.Metercurrentreadingddate).ToList(), StringComparer.OrdinalIgnoreCase);

            foreach (var meterId in meterIds)
            {
                groupedReadings.TryGetValue(meterId, out var readingsForMeter);
                readingsForMeter ??= new List<Meterreading>();

                var minDate = meterRanges[meterId].Min;
                var maxDate = meterRanges[meterId].Max;

                // --- Previous 2 readings before batch (DB query would be better for huge datasets)
                var previousTwo = readingsForMeter
                    .Where(r => r.Metercurrentreadingddate < minDate)
                    .OrderByDescending(r => r.Metercurrentreadingddate)
                    .Take(2)
                    .OrderBy(r => r.Metercurrentreadingddate)
                    .ToList();

                // --- Batch readings in range
                var batchReadings = readingsForMeter
                    .Where(r => r.Metercurrentreadingddate >= minDate && r.Metercurrentreadingddate <= maxDate)
                    .ToList();

                result[meterId] = previousTwo.Concat(batchReadings).ToList();
            }

            return result;
        }

        public async Task<Meterreading> GetById(long id)
        {
            return await _dbContext.Meterreadings.FirstOrDefaultAsync(m => m.Meterreadingid == id);
        }

        /// <summary>
        /// Method for Get Meter Details Data
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360MeterDetailViewModel>, int)> GetConsumer360MeterDetailData(Consumer360SearchParam searchParam)
        {
            var _data = await (from mr in _dbContext.Meterreadings.AsNoTracking()
                               join fd in _dbContext.FinancialYearDetails.AsNoTracking() on mr.Finyeardetailid equals fd.Id
                               join f in _dbContext.FinancialYears.AsNoTracking() on mr.Finyearid equals f.Id
                               join cwm in _dbContext.ConsumerWiseMeters.AsNoTracking() on mr.Meterid equals cwm.MeterNo
                               join csi in _dbContext.ConsumerSupplyInfos.AsNoTracking() on cwm.ConsumerId equals csi.ConsumerId
                               join c in _dbContext.Consumers.AsNoTracking() on cwm.ConsumerId equals c.Consumerid
                               join m in _dbContext.Meters.AsNoTracking() on cwm.MeterId equals m.Id
                               join l1 in _dbContext.Lookups.AsNoTracking() on m.Metertype equals l1.Id into l1Join
                               from l1 in l1Join.DefaultIfEmpty()
                               join l2 in _dbContext.Lookups.AsNoTracking() on m.Status equals l2.Id into l2Join
                               from l2 in l2Join.DefaultIfEmpty()
                               join l3 in _dbContext.Lookups.AsNoTracking() on m.Communicationtype equals l3.Id into l3Join
                               from l3 in l3Join.DefaultIfEmpty()
                               join s in _dbContext.Supplytypes.AsNoTracking() on csi.ConnectionTypeId equals s.Supplytypeid into sJoin
                               from s in sJoin.DefaultIfEmpty()
                               join lkpmtcat in _dbContext.Lookups.AsNoTracking() on m.MeterCategory equals lkpmtcat.Id into lkpmtcatJoin
                               from lkpmtcat in lkpmtcatJoin.DefaultIfEmpty()
                               join lkpmtown in _dbContext.Lookups.AsNoTracking() on cwm.MeterOwnerType equals lkpmtown.Id into lkpmtownJoin
                               from lkpmtown in lkpmtownJoin.DefaultIfEmpty()
                               where cwm.ConsumerId == searchParam.ConsumerId
                               orderby fd.Startdate descending
                               select new Consumer360MeterDetailViewModel
                               {
                                   Month = fd.Monthname,
                                   Year = f.Finyearname,
                                   MeterId = m.Id,
                                   MeterNo = m.Meterid,
                                   MeterMake = m.Metermanufacturename,
                                   MeterType = m.Phase != null ? l1.Longdescription : null,
                                   ConnectionType = s != null ? s.Supplytypesyscode : null,
                                   Communicationtype = m.Communicationtype != null ? l3.Longdescription : null,
                                   MeterRatio = m.Accuracyclass,
                                   Accuracy = m.Accuracyclass,
                                   MF = m.MF,
                                   MeterInstallDate = cwm.MeterInstallDate,
                                   InitialMeterUnit = cwm.InitialmMeterunits,
                                   PresentReadingDate = mr.Metercurrentreadingddate,
                                   PresentReading = mr.Metercurrreading,
                                   PreviousReading = mr.Meterpastreading,
                                   PreviousReadingDate = mr.Meterpastreadingdate,
                                   Consumption = mr.Meterconsumeunits,
                                   MeterStatus = m.Status != null ? l2.Longdescription : null,
                                   MeterTestingReading = 0,
                                   ConsumerNo = c.ConsumerNo,
                                   MeterOwnerType = cwm.MeterOwnerType != null ? lkpmtown.Longdescription : null,
                                   MaterCategory = m.MeterCategory != null ? lkpmtcat.Longdescription : null
                               }).ToListAsync();

            int total = _data.Count();
            _data = _genericUtility.UsePagingSortingInData(_data, searchParam.PageNo, searchParam.PageSize, searchParam.OrderByColumn, searchParam.OrderBy);
            var result = _data.ToList();

            return (result, total);
        }

        public async Task<MeterReadingDTO> GetManualMeterReding(bool isConsumer, string searchNumber, int finyearid, int finyeardetailid, string serviceType)
        {
            MeterReadingDTO meterReadingDTO = new();
            var _finyearMonth = await _dbContext.FinancialYearDetails.Where(f => f.Id == finyeardetailid).FirstOrDefaultAsync();
            bool isBillGenerate = false;
            ConsumerDetailsViewModel consumerDetailsViewModel = new();

            // Get Consumer info from ConsumerNo/MSN
            if (isConsumer)
            {
                // for consumer_no
                consumerDetailsViewModel = await (from c in _dbContext.Consumers.AsNoTracking()
                                                  join m in _dbContext.Meters.AsNoTracking() on c.Meterid equals m.Meterid
                                                  join cwm in _dbContext.ConsumerWiseMeters.AsNoTracking()
                                                                    on new { c.Consumerid, MeterId = m.Id }
                                                                    equals new { Consumerid = cwm.ConsumerId, cwm.MeterId }
                                                  join d in _dbContext.Adminhierarchies.AsNoTracking() on c.Adminhierarchyid equals d.Adminhierarchyid
                                                  join cs in _dbContext.Consumertariffcategorysupplytypes.AsNoTracking() on c.Consumerid equals cs.Consumerid
                                                  join st in _dbContext.Supplytypes.AsNoTracking() on cs.Supplytypeid equals st.Supplytypeid
                                                  join tc in _dbContext.Tariffcategories.AsNoTracking() on cs.Tariffcategoryid equals tc.TariffCategoryId
                                                  join lk in _dbContext.Lookups.AsNoTracking() on m.Phase equals lk.Id into lkJoin
                                                  from lk in lkJoin.DefaultIfEmpty()
                                                  where c.IsActive == true && m.IsActive == true
                                                  && c.ConsumerNo == searchNumber
                                                  select new ConsumerDetailsViewModel
                                                  {
                                                      ConsumerNo = c.ConsumerNo,
                                                      ConsumerMSN = m.Meterserialno,
                                                      ConsumerName = c.Fullname,
                                                      AdminHierarchyDesc = d.Adminhierarchyshortdesc,
                                                      SupplyType = st.Supplytypesyscode,
                                                      MeterPhaseType = m.Phase ?? 0,
                                                      Meterinstallationdate = cwm.MeterInstallDate,
                                                      MeterId = m.Meterid,
                                                      TariffCategoryId = tc.TariffCategoryId,
                                                      TariffCategory = tc.TariffCategoryShortDesc,
                                                      MF = m.MF,
                                                      MeterPhase = lk.Longdescription,
                                                      ConsumerId = c.Consumerid,
                                                      UtilityType = serviceType,
                                                      Maxthresholdlimit = m.Displaydigit
                                                  }).FirstOrDefaultAsync();
            }
            else
            {
                //for MSN
                consumerDetailsViewModel = await (from c in _dbContext.Consumers.AsNoTracking()
                                                  join m in _dbContext.Meters.AsNoTracking() on c.Meterid equals m.Meterid
                                                  join cwm in _dbContext.ConsumerWiseMeters.AsNoTracking()
                                                                    on new { c.Consumerid, MeterId = m.Id }
                                                                    equals new { Consumerid = cwm.ConsumerId, cwm.MeterId }
                                                  join d in _dbContext.Adminhierarchies.AsNoTracking() on c.Adminhierarchyid equals d.Adminhierarchyid
                                                  join cs in _dbContext.Consumertariffcategorysupplytypes.AsNoTracking() on c.Consumerid equals cs.Consumerid
                                                  join st in _dbContext.Supplytypes.AsNoTracking() on cs.Supplytypeid equals st.Supplytypeid
                                                  join tc in _dbContext.Tariffcategories.AsNoTracking() on cs.Tariffcategoryid equals tc.TariffCategoryId
                                                  join lk in _dbContext.Lookups.AsNoTracking() on m.Metertype equals lk.Id into lkJoin
                                                  from lk in lkJoin.DefaultIfEmpty()
                                                  where c.IsActive == true && m.IsActive == true
                                                  && m.Meterserialno == searchNumber
                                                  select new ConsumerDetailsViewModel
                                                  {
                                                      ConsumerNo = c.ConsumerNo,
                                                      ConsumerMSN = m.Meterserialno,
                                                      ConsumerName = c.Fullname,
                                                      AdminHierarchyDesc = d.Adminhierarchyshortdesc,
                                                      SupplyType = st.Supplytypesyscode,
                                                      MeterPhaseType = m.Metertype ?? 0,
                                                      Meterinstallationdate = cwm.MeterInstallDate,
                                                      MeterId = m.Meterid,
                                                      TariffCategoryId = tc.TariffCategoryId,
                                                      TariffCategory = tc.TariffCategoryShortDesc,
                                                      MF = m.MF,
                                                      MeterPhase = lk.Longdescription,
                                                      ConsumerId = c.Consumerid,
                                                      UtilityType = serviceType,
                                                      Maxthresholdlimit = m.Displaydigit
                                                  }).FirstOrDefaultAsync();
            }
            meterReadingDTO.ConsumerDetailsVM = consumerDetailsViewModel;

            // Get Bill generation info
            var billDetails = await _dbContext.BillingHeaders.Where(h => h.ConsumerId == consumerDetailsViewModel.ConsumerId
                              && (h.FinyearId > finyearid || (h.FinyearId == finyearid && h.FinyearDetailId >= finyeardetailid))).FirstOrDefaultAsync();
            if (billDetails == null)
            {
                isBillGenerate = false;
            }
            else
            {
                isBillGenerate = true;
            }

            //Get Meter Reading Details
            var meterReadingDetail = (from mr in _dbContext.Meterreadings
                                      where mr.Meterid == consumerDetailsViewModel.MeterId
                                      && mr.IsActive == true && mr.Finyearid == finyearid && mr.Finyeardetailid == finyeardetailid
                                      orderby mr.Meterreadingid descending
                                      select mr).FirstOrDefault();

            var lastMeterReading = (from mr in _dbContext.Meterreadings
                                    where mr.Meterid == consumerDetailsViewModel.MeterId
                                    && mr.IsActive == true && mr.Metercurrentreadingddate < (_finyearMonth.Startdate)
                                    orderby mr.Metercurrentreadingddate descending
                                    select mr).FirstOrDefault();

            if (meterReadingDetail == null)
            {
                ConfigurationViewModel configurationViewModel = new ConfigurationViewModel
                {
                    BillMonth = _finyearMonth.Startdate.Month,
                    BillYear = _finyearMonth.Startdate.Year,
                    BillPeriodFrom = new DateTime(_finyearMonth.Startdate.Year, _finyearMonth.Startdate.Month, 1),
                    BillPeriodTo = new DateTime(_finyearMonth.Startdate.Year, _finyearMonth.Startdate.Month, DateTime.DaysInMonth(_finyearMonth.Startdate.Year, _finyearMonth.Startdate.Month)),
                    ReadingDate = new DateTime(_finyearMonth.Startdate.Year, _finyearMonth.Startdate.Month, DateTime.DaysInMonth(_finyearMonth.Startdate.Year, _finyearMonth.Startdate.Month)),
                };
                meterReadingDTO.ConfigurationVM = configurationViewModel;
            }
            else
            {
                ConfigurationViewModel configurationViewModel = new ConfigurationViewModel
                {
                    BillMonth = meterReadingDetail.Meterreadingmonth ?? 0,
                    BillYear = meterReadingDetail.Meterreadingyear ?? 0,
                    BillPeriodFrom = new DateTime((meterReadingDetail.Meterreadingyear ?? 0), (meterReadingDetail.Meterreadingmonth ?? 0), 1),
                    BillPeriodTo = new DateTime((meterReadingDetail.Meterreadingyear ?? 0), (meterReadingDetail.Meterreadingmonth ?? 0), DateTime.DaysInMonth((meterReadingDetail.Meterreadingyear ?? 0), (meterReadingDetail.Meterreadingmonth ?? 0))),
                    ReadingDate = (DateTime)meterReadingDetail.Metercurrentreadingddate,
                };
                meterReadingDTO.ConfigurationVM = configurationViewModel;
            }

            ManualMeterReadingDetailViewModel meterReadingDetailViewModel = new();
            meterReadingDetailViewModel.isBillGenerate = isBillGenerate;
            meterReadingDetailViewModel.LastReadingScm = lastMeterReading?.Metercurrreading ?? 0;
            meterReadingDetailViewModel.LastRedingDate = lastMeterReading?.Metercurrentreadingddate;
            meterReadingDetailViewModel.LastConsumeUnit = lastMeterReading?.Meterconsumeunits ?? 0;
            meterReadingDetailViewModel.mf = consumerDetailsViewModel?.MF ?? 0;
            meterReadingDetailViewModel.Remarks = meterReadingDetail?.Remarks ?? string.Empty;
            meterReadingDetailViewModel.ReadingStatus = meterReadingDetail?.Status ?? string.Empty;
            meterReadingDetailViewModel.MeterReadingDate = meterReadingDetail?.Metercurrentreadingddate;
            meterReadingDetailViewModel.isBillGenerate = isBillGenerate;
            meterReadingDTO.MeterReadingDetailVM = meterReadingDetailViewModel;
            meterReadingDTO.isBillGenerated = isBillGenerate;

            //final return
            return meterReadingDTO;
        }

        public async Task<Meterreading> GetLatestMeterReadingByMeterId(string meterId)
        {
            var latestReading = await _dbContext.Meterreadings
                .Where(m => m.Meterid == meterId)
                .OrderByDescending(m => m.Metercurrentreadingddate)
                .FirstOrDefaultAsync();
            return latestReading;
        }
    }
}

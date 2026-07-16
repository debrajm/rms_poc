using System.Linq.Expressions;
using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class DumpMeterRepository : Repository<Meterimportdump>, IDumpMeterRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public DumpMeterRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }
        public IList<DumpMeterMasterViewModel> GetAllDumpMeterData()
        {
                var objdata = (from m in _dbContext.Meterimportdumps
                               where m.Isvalidate == true && m.Isapprove == true && m.Isprocess != 2
                               orderby m.Id descending
                               select new DumpMeterMasterViewModel
                               {
                                   //Id = m.Id,
                                   Meterserialno = m.Msn,
                                   Metermanufacturename = m.Makeofmeter,
                                   Phase = m.Phase,
                                   Metertype = m.Type,
                                   Accuracyclass = m.Accuracyclass,
                                   Displaydigit = m.Displaydigit,
                                   Currentrating = m.Currentrating,
                                   Protocol = m.Protocol,
                                   Ib = m.Ib == null ? 0 : Convert.ToInt32(m.Ib),
                                   Imax = m.Imax == null ? 0 : Convert.ToInt32(m.Imax),
                                   Volume = m.Volume == null ? 0 : Convert.ToDecimal(m.Volume),
                                   Qmin = m.Qmin == null ? 0 : Convert.ToDecimal(m.Qmin),
                                   Qt = m.Qt == null ? 0 : Convert.ToDecimal(m.Qt),
                                   Qmax = m.Qmax == null ? 0 : Convert.ToDecimal(m.Qmax),
                                   Pmax = m.Pmax == null ? 0 : Convert.ToDecimal(m.Pmax),
                                   Communicationtype = m.Communicationtype,
                                   Status = m.Status,
                                   MF = m.MF == null ? 0 : m.MF,
                                   InitialReading = m.InitialReading == null ? 0 : m.InitialReading
                               }).ToList();

                return objdata;
        }
        public async Task<List<Meterimportdump>> GetMeterDataFromDump(string utilityType)
        {
            return await _dbContext.Meterimportdumps.Where(a => a.Isvalidate == false && a.Utilitytype == utilityType).ToListAsync();
        }
        public async Task<List<Meterimportdump>> GetValidateMeterDataFromDump(string utilityType)
        {
            return await _dbContext.Meterimportdumps.Where(x => x.Isvalidate == true && x.Isapprove == false && x.Utilitytype == utilityType && x.Isprocess != (int)ProcessFlowType.Error).ToListAsync();
        }
        public async Task<List<Meterimportdump>> GetAprovedMeterDataFromDump(string utilityType)
        {
            return await _dbContext.Meterimportdumps.Where(x => x.Isvalidate == true && x.Isapprove == true && x.Utilitytype == utilityType && (x.Isprocess == (int)ProcessFlowType.Upload || x.Isprocess == (int)ProcessFlowType.Modify)).ToListAsync();
        }
        public async Task<ValidationCount> GetMeterValidationCount()
        {

            ValidationCount objCount = new ValidationCount();

            objCount.PendingValidation = _dbContext.Meterimportdumps.AsNoTracking().Where(a => a.Isvalidate == false && a.Isapprove == false && a.Isprocess == (int)ProcessFlowType.Upload).Count();
            objCount.Valid = _dbContext.Meterimportdumps.AsNoTracking().Where(a => a.Isvalidate == true && a.Isapprove == false).Count();
            objCount.Invalid = _dbContext.Meterimportdumps.AsNoTracking().Where(a => a.Isvalidate == false && a.Isapprove == false && a.Isprocess == (int)ProcessFlowType.Error).Count();                      
            objCount.Approve = _dbContext.Meterimportdumps.AsNoTracking().Where(a => a.Isvalidate == true && a.Isapprove == true && a.Isprocess != (int)ProcessFlowType.Processed).Count();
            objCount.All = _dbContext.Meterimportdumps.AsNoTracking().Where(a => a.Isprocess != (int)ProcessFlowType.Processed).Count();
            return objCount;

        }

        public async Task<(List<MeterImportDumpDisplayViewModel> ImportDumpDataViewModel, int Total)> GetMeterDataFromDumpAfterUpload(Expression<Func<Meterimportdump, bool>> ImportDumpPredicate, BaseSearchShortParams paramsObj)
        {
            int iPageNo = paramsObj.PageNo;
            int iPagesize = paramsObj.PageSize;
            int totalnoRowCnt = 0;

            var query = await (from res in _dbContext.Meterimportdumps.Where(ImportDumpPredicate)
                               orderby res.Id descending
                               select new MeterImportDumpDisplayViewModel
                               {
                                   Msn = res.Msn,
                                   Makeofmeter = res.Makeofmeter,
                                   Phase = res.Phase,
                                   Type = res.Type,
                                   Accuracyclass = res.Accuracyclass,
                                   Displaydigit = res.Displaydigit,
                                   Currentrating = res.Currentrating,
                                   Protocol = res.Protocol,
                                   Ib = res.Ib,
                                   Imax = (res.Imax),
                                   Volume = (res.Volume),
                                   Qmin = (res.Qmin),
                                   Qt = (res.Qt),
                                   Qmax = (res.Qmax),
                                   Pmax = (res.Pmax),
                                   Communicationtype = res.Communicationtype,
                                   Status = res.Status,
                                   Isvalidate = res.Isvalidate,
                                   Isapprove = res.Isapprove,
                                   Isprocess = res.Isprocess,
                                   MF = res.MF,
                                   InitialReading = res.InitialReading,
                               }).ToListAsync();


            var MeterImportDump = query;

            if (MeterImportDump != null && MeterImportDump.Count > 0)
            {
                if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                {
                    MeterImportDump = _genericMethodUtility.FilterListData(MeterImportDump, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                }

                totalnoRowCnt = MeterImportDump.Count();

                MeterImportDump = _genericMethodUtility.UsePagingSortingInData(MeterImportDump, paramsObj.PageNo, paramsObj.PageSize, paramsObj.OrderByColumn, paramsObj.OrderBy);

            }

            int total = totalnoRowCnt;
            return (MeterImportDump, total);
        }
        public async Task<int> CheckMeterNumberAlreadyValidated(string msnNo)
        {
            if (!string.IsNullOrEmpty(msnNo))
            {
                return await _dbContext.Meterimportdumps
                    .Where(s => s.Msn == msnNo && s.Isvalidate == true && s.IsActive == true
                    && s.IsDeleted == false).CountAsync();
            }
            return 0;
        }

        public async Task BulkUpdateAsync(List<Meterimportdump> meters)
        {
            await _dbContext.BulkUpdateAsync(meters);
        }
        public async Task<List<MeterValidationInfoViewModel>> GetMeterValidationInfo()
        {
            var obj = await (from e in _dbContext.ErrorLogInfos
                             join md in _dbContext.Meterimportdumps 
                             on e.PropertyName equals md.Msn
                             where e.IsActive == true
                             orderby e.CreatedOn descending
                             select new MeterValidationInfoViewModel
                             {
                                 Id = e.Id,
                                 MSN = md.Msn,
                                 LogType = e.LogType ?? string.Empty,
                                 LogMessage = e.LogMessage,
                                 ApplicationName = e.ApplicationName,
                                 ProcessInfo = e.ProcessInfo,
                                 LogTrace = e.LogTrace,
                                 UserId = e.UserId,
                                 CreatedOn = e.CreatedOn
                             }).AsNoTracking().ToListAsync();
            return obj;
        }

        public async Task<List<Meterimportdump>> GetMeterimportdumps()
        {
            return await _dbContext.Meterimportdumps.AsNoTracking().ToListAsync();
        }

        public async Task BulkInsertOrUpdateAsync(List<Meterimportdump> meters, BulkConfig bulkConfig)
        {
            await _dbContext.BulkInsertOrUpdateAsync(meters, bulkConfig);
        }

        public async Task BulkUpdateAsync(List<Meterimportdump> meters, BulkConfig bulkConfig)
        {
            await _dbContext.BulkUpdateAsync(meters, bulkConfig);
        }
    }
}

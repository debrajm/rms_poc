using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class MeterRepository : Repository<Meter>, IMeterRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public MeterRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }
        public MeterMasterViewModel GetMeterById(string meterId, string utilityType)
        {
            MeterMasterViewModel meterViewModels = new MeterMasterViewModel();

            if (utilityType == ServiceType.GAS.ToString())
            {
                meterViewModels = (from m in _dbContext.Meters
                                   join lk1 in _dbContext.Lookups on m.Protocol equals lk1.Id
                                   join lk2 in _dbContext.Lookups on m.Communicationtype equals lk2.Id
                                   join lk3 in _dbContext.Lookups on m.Status equals lk3.Id
                                   where m.IsActive == true && m.IsDeleted == false
                                   && m.Meterid == meterId
                                   select new MeterMasterViewModel()
                                   {
                                       Id = m.Id,
                                       Meterid = m.Meterid,
                                       Meteraltid = m.Meteraltid,
                                       Metersyscode = m.Metersyscode,
                                       Metershortdesc = m.Metershortdesc,
                                       Meterlongdesc = m.Meterlongdesc,
                                       Meterserialno = m.Meterserialno,
                                       Metermanufactureno = m.Metermanufactureno ?? null,
                                       Metertype = m.Metertype,
                                       Deviceno = m.Deviceno ?? null,
                                       Isactive = m.IsActive,
                                       //PhaseDesc = lk.Longdescription ?? null,
                                       Accuracyclass = m.Accuracyclass ?? null,
                                       Displaydigit = m.Displaydigit ?? null,
                                       Currentrating = m.Currentrating ?? null,
                                       ProtocolDesc = lk1.Longdescription ?? null,
                                       CommunicationtypeDesc = lk2.Longdescription ?? null,
                                       StatusDesc = lk3.Longdescription ?? null,
                                       Ibval = m.Ibval ?? null,
                                       Imaxval = m.Imaxval ?? null,
                                       Volumeval = m.Volumeval ?? null,
                                       Qminval = m.Qminval ?? null,
                                       Qtval = m.Qtval ?? null,
                                       Qmaxval = m.Qmaxval ?? null,
                                       Pmaxval = m.Pmaxval ?? null,
                                       Createddate = DateTime.SpecifyKind((DateTime)m.CreatedOn, DateTimeKind.Local)
                                   }).FirstOrDefault();

            }
            else if (utilityType == ServiceType.ENERGY.ToString())
            {
                meterViewModels = (from m in _dbContext.Meters
                                   join lk in _dbContext.Lookups on m.Phase equals lk.Id
                                   join lk1 in _dbContext.Lookups on m.Protocol equals lk1.Id
                                   join lk2 in _dbContext.Lookups on m.Communicationtype equals lk2.Id
                                   join lk3 in _dbContext.Lookups on m.Status equals lk3.Id
                                   where m.IsActive == true && m.IsDeleted == false
                                   && m.Meterid == meterId
                                   select new MeterMasterViewModel()
                                   {
                                       Id = m.Id,
                                       Meterid = m.Meterid,
                                       Meteraltid = m.Meteraltid,
                                       Metersyscode = m.Metersyscode,
                                       Metershortdesc = m.Metershortdesc,
                                       Meterlongdesc = m.Meterlongdesc,
                                       Meterserialno = m.Meterserialno,
                                       Metermanufactureno = m.Metermanufactureno ?? null,
                                       Metertype = m.Metertype,
                                       Deviceno = m.Deviceno ?? null,
                                       Isactive = m.IsActive,
                                       PhaseDesc = lk.Longdescription ?? null,
                                       Accuracyclass = m.Accuracyclass ?? null,
                                       Displaydigit = m.Displaydigit ?? null,
                                       Currentrating = m.Currentrating ?? null,
                                       ProtocolDesc = lk1.Longdescription ?? null,
                                       CommunicationtypeDesc = lk2.Longdescription ?? null,
                                       StatusDesc = lk3.Longdescription ?? null,
                                       Ibval = m.Ibval ?? null,
                                       Imaxval = m.Imaxval ?? null,
                                       Volumeval = m.Volumeval ?? null,
                                       Qminval = m.Qminval ?? null,
                                       Qtval = m.Qtval ?? null,
                                       Qmaxval = m.Qmaxval ?? null,
                                       Pmaxval = m.Pmaxval ?? null,
                                       Createddate = DateTime.SpecifyKind((DateTime)m.CreatedOn, DateTimeKind.Local)
                                   }).FirstOrDefault();
            }
            return meterViewModels;
        }

        public async Task<List<Meter?>> GetMetersByIdsAsync(List<string> meterIds, string utilityType)
        {
            var query = await (from m in _dbContext.Meters
                               where meterIds.Contains(m.Meterid)
                               && m.Meterid != null
                               && m.IsActive == true
                               && m.IsDeleted == false
                               select new Meter
                               {
                                   Id = m.Id,
                                   Meterid = m.Meterid
                               }
                         ).ToListAsync();
            return query;
        }

        public async Task<Meter?> GetMeterByIdAsync(string msn, string utilityType)
        {
            var query = await (from m in _dbContext.Meters
                               where m.Meterid.ToLower().Equals(msn.ToLower())
                               && m.IsActive == true
                               && m.IsDeleted == false
                               select new Meter
                               {
                                   Id = m.Id,
                                   Meterid = m.Meterid
                               }
                             ).FirstOrDefaultAsync();
            return query;
        }

        public IList<MeterMasterViewModel> GetAllMeterData(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var objdata = (from m in _dbContext.Meters
                               join lk1 in _dbContext.Lookups on m.Protocol equals lk1.Id
                               join lk2 in _dbContext.Lookups on m.Communicationtype equals lk2.Id
                               join lk3 in _dbContext.Lookups on m.Status equals lk3.Id
                               orderby m.Meterid descending
                               select new MeterMasterViewModel
                               {
                                   Id = m.Id,
                                   Meterid = m.Meterid,
                                   Meteraltid = m.Meteraltid,
                                   Meterserialno = m.Meterserialno,
                                   Metermanufactureno = m.Metermanufactureno ?? null,
                                   Metertype = m.Metertype,
                                   Deviceno = m.Deviceno ?? null,
                                   Isactive = m.IsActive,
                                   Accuracyclass = m.Accuracyclass ?? null,
                                   Displaydigit = m.Displaydigit ?? null,
                                   Currentrating = m.Currentrating ?? null,
                                   ProtocolDesc = lk1.Longdescription ?? null,
                                   CommunicationtypeDesc = lk2.Longdescription ?? null,
                                   StatusDesc = lk3.Longdescription ?? null,
                                   Ibval = m.Ibval ?? null,
                                   Imaxval = m.Imaxval ?? null,
                                   Volumeval = m.Volumeval ?? null,
                                   Qminval = m.Qminval ?? null,
                                   Qtval = m.Qtval ?? null,
                                   Qmaxval = m.Qmaxval ?? null,
                                   Pmaxval = m.Pmaxval ?? null,
                                   Createddate = DateTime.SpecifyKind((DateTime)m.CreatedOn, DateTimeKind.Local)
                               }).ToList();

                if (objdata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        objdata = _genericMethodUtility.FilterListData(objdata, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = objdata.Count();

                    objdata = _genericMethodUtility.UsePagingSortingInData(objdata, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    objdata.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return objdata;
            }
            else
                return null;
        }

        public IList<MeterDumpViewModel> GetAllMeterDumpData(BaseSearchShortParams paramsObj, string utilityType)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var objdata = (from m in _dbContext.Meterimportdumps
                               orderby m.Id descending
                               where m.Utilitytype == utilityType
                               select new MeterDumpViewModel
                               {
                                   Id = m.Id,
                                   Msn = m.Msn ?? null,
                                   Makeofmeter = m.Makeofmeter ?? null,
                                   Phase = m.Phase ?? null,
                                   Type = m.Type ?? null,
                                   Accuracyclass = m.Accuracyclass ?? null,
                                   Displaydigit = m.Displaydigit ?? null,
                                   Currentrating = m.Currentrating ?? null,
                                   Protocol = m.Protocol ?? null,
                                   Ib = m.Ib ?? null,
                                   Imax = m.Imax ?? null,
                                   Volume = m.Volume ?? null,
                                   Qmin = m.Qmin ?? null,
                                   Qt = m.Qt ?? null,
                                   Qmax = m.Qmax ?? null,
                                   Pmax = m.Pmax ?? null,
                                   Communicationtype = m.Communicationtype ?? null,
                                   Status = m.Status ?? null,
                                   Utilitytype = m.Utilitytype ?? null,
                               }).ToList();

                if (objdata.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        objdata = _genericMethodUtility.FilterListData(objdata, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = objdata.Count();

                    objdata = _genericMethodUtility.UsePagingSortingInData(objdata, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    objdata.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return objdata;
            }
            else
                return null;
        }

        public MeterDumpViewModel GetDumpMeterById(string meterId)
        {
            var meterDumpViewModels = (from m in _dbContext.Meterimportdumps
                                       where m.IsActive == true && m.IsDeleted == false
                                       && m.Msn == meterId
                                       select new MeterDumpViewModel()
                                       {
                                           Id = m.Id,
                                           Msn = m.Msn,
                                           Makeofmeter = m.Makeofmeter ?? null,
                                           Phase = m.Phase ?? null,
                                           Type = m.Type ?? null,
                                           Accuracyclass = m.Accuracyclass ?? null,
                                           Displaydigit = m.Displaydigit ?? null,
                                           Currentrating = m.Currentrating ?? null,
                                           Protocol = m.Protocol ?? null,
                                           Ib = m.Ib ?? null,
                                           Imax = m.Imax ?? null,
                                           Volume = m.Volume ?? null,
                                           Qmin = m.Qmin ?? null,
                                           Qt = m.Qt ?? null,
                                           Qmax = m.Qmax ?? null,
                                           Pmax = m.Pmax ?? null,
                                           Communicationtype = m.Communicationtype ?? null,
                                           Status = m.Status ?? null,
                                           Utilitytype = m.Utilitytype ?? null,
                                       }).FirstOrDefault();

            return meterDumpViewModels;
        }

        public async Task<IList<MeterMasterViewModel>> GetAllMeterDataForChecking()
        {
            var objdata = await (from m in _dbContext.Meters
                                 where m.IsActive == true && m.IsDeleted == false
                                 orderby m.Meterid
                                 select new MeterMasterViewModel
                                 {
                                     Id = m.Id,
                                     Meterid = m.Meterid,
                                     Meteraltid = m.Meteraltid
                                 }).ToListAsync();
            return objdata;
        }

        public async Task<List<MeterMasterViewModel>> GetUnassignedMeterByMSN(string msn)
        {
            var meters = (from m in _dbContext.Meters.Where(m => m.Meterid != null && m.Meterid.ToLower().StartsWith(msn.ToLower()) && m.IsActive == true && m.IsDeleted == false)
                          join c in _dbContext.Consumers on m.Meterid equals c.Meterid into consumerGroup
                          from c in consumerGroup.DefaultIfEmpty()
                          join lkpc in _dbContext.Lookups on m.MeterCategory equals lkpc.Id into lkpcJoin
                          from lkpc in lkpcJoin.DefaultIfEmpty()
                          where c == null
                          select new MeterMasterViewModel
                          {
                              Id = m.Id,
                              Meterid = m.Meterid,
                              Displaydigit = m.Displaydigit,
                              MF = m.MF,
                              Communicationtype = m.Communicationtype,
                              InitialMeterUnit = m.InitialMeterUnit,
                              MeterCategory = m.MeterCategory,
                              MeterCategoryDesc = lkpc.Longdescription,
                              TenderNo = m.TenderNo,
                              Phase = m.Phase,
                              Metermanufacturename = m.Metermanufacturename,
                              Accuracyclass = m.Accuracyclass,
                              Metertype = m.Metertype
                          }
              );
            return await meters.ToListAsync();
        }

        public async Task<Meter?> GetMeterByMSN(string msn)
        {
            return await (from m in _dbContext.Meters
                          where m.Meterid != null
                          && m.Meterid.ToLower().Equals(msn.ToLower())
                          && m.IsActive == true
                          && m.IsDeleted == false
                          select new Meter
                          {
                              Id = m.Id,
                              Meterid = m.Meterid
                          }
             ).FirstOrDefaultAsync();
        }

        public async Task<List<string>> GetAllAssignedMsns()
        {
            return await _dbContext.Consumers
                .Where(m => !string.IsNullOrEmpty(m.Meterid) && m.IsActive == true)
                .Select(m => m.Meterid.Trim())
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<Meter>> GetAllMSN()
        {
            return await _dbContext.Meters.Where(c => c.IsActive == true && c.IsDeleted == false).ToListAsync();
        }

        public async Task<Meter> GetById(int id)
        {
            return await _dbContext.Meters.FirstOrDefaultAsync(m => m.Id == id && m.IsActive == true && m.IsDeleted == false);
        }
    }
}

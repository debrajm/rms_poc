using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.NCMS;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Dynamic.Core;


namespace EsaySoft.Rms.API.Repository.Implementations.NCMS
{
    public class ApplicationRepository : Repository<Application>, IApplicationRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly ILogger _logger;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ApplicationRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<IList<Lookup>> GetLookupByLookupCategory(string type)
        {
            type = type ?? string.Empty;
            return await (from lk in _dbContext.Lookups
                          where lk.Lookupcategory != null && lk.Lookupcategory.ToUpper() == type.ToUpper() && lk.IsActive && !lk.IsDeleted
                          orderby lk.Id ascending
                          select new Lookup
                          {
                              Id = lk.Id,
                              Syscode = lk.Syscode,
                              Shortdescription = lk.Shortdescription,
                              Longdescription = lk.Longdescription,
                              Lookupcategory = lk.Lookupcategory,
                              Lookupvalue = lk.Lookupvalue,
                              Parentid = lk.Parentid
                          }).ToListAsync();
        }

        public async Task<IList<string>> GetNearestConsumerId(string? consumerid)
        {
            return await _dbContext.Consumers
                .Where(s => Convert.ToString(s.Consumerid).Contains(consumerid ?? string.Empty))
                .Select(s => Convert.ToString(s.Consumerid)).ToListAsync();
        }

        public async Task<IList<Country>> GetCountryNames(string? countryText)
        {
            var query = _dbContext.Countrys.AsQueryable();

            if (!string.IsNullOrWhiteSpace(countryText))
            {
                query = query.Where(c => c.CountryName != null && c.CountryName.ToUpper().StartsWith(countryText.ToUpper()));
            }

            return await query.Where(c => c.IsActive && !c.IsDeleted)
                .Select(c => new Country
                {
                    CountryId = c.CountryId,
                    CountryCode = c.CountryCode,
                    CountryName = c.CountryName
                }).ToListAsync();
        }

        public async Task<IList<State>> GetStatesNames(string? StateText, int countryId)
        {
            var query = _dbContext.States.AsQueryable();

            if (!string.IsNullOrWhiteSpace(StateText))
            {
                query = query.Where(s => s.StateName != null && s.StateName.ToUpper().StartsWith(StateText.ToUpper()));
            }

            if (countryId > default(int))
            {
                query = query.Where(s => s.CountyId == countryId);
            }

            return await query.Where(s => s.IsActive && !s.IsDeleted)
                .Select(s => new State
                {
                    StateId = s.StateId,
                    StateCode = s.StateCode,
                    StateName = s.StateName,
                    CountyId = s.CountyId
                })
                .OrderBy(s => s.StateName).Take(15).ToListAsync();
        }

        public async Task<IList<City>> GetCityNames(string? CityText, int stateId)
        {
            var query = _dbContext.Citys.AsQueryable();

            if (!string.IsNullOrWhiteSpace(CityText))
            {
                query = query.Where(c => c.CityName != null && c.CityName.ToUpper().StartsWith(CityText.ToUpper()));
            }

            if (stateId > default(int))
            {
                query = query.Where(c => c.StateId == stateId);
            }

            return await query.Where(c => c.IsActive && !c.IsDeleted)
                .Select(c => new City
                {
                    CityId = c.CityId,
                    CityCode = c.CityCode,
                    CityName = c.CityName,
                    StateId = c.StateId
                })
                .OrderBy(s => s.CityName).Take(15).ToListAsync();
        }

        public async Task<IList<Street>> GetStreetNames(string? StreetText, int cityId)
        {
            var query = _dbContext.Streets.AsQueryable();

            if (!string.IsNullOrWhiteSpace(StreetText))
            {
                query = query.Where(s => s.StreetName != null && s.StreetName.ToUpper().StartsWith(StreetText.ToUpper()));
            }

            if (cityId > default(int))
            {
                query = query.Where(s => s.CityId == cityId);
            }

            return await query.Where(s => s.IsActive && !s.IsDeleted)
                .Select(s => new Street
                {
                    StreetId = s.StreetId,
                    StreetCode = s.StreetCode,
                    StreetName = s.StreetName,
                    CityId = s.CityId
                })
                .OrderBy(s => s.StreetName).Take(15).ToListAsync();
        }

        public async Task<IList<AdminHierarchyViewModel>> GetOfficeSelectionByConsumerId(long ConsumerId)
        {
            return await (from ad in _dbContext.Adminhierarchies
                          join cn in _dbContext.Consumers
                          on ad.Adminhierarchyid equals cn.Adminhierarchyid
                          where cn.Consumerid == ConsumerId
                          && cn.IsActive && !cn.IsDeleted
                          select new AdminHierarchyViewModel
                          {
                              Adminhierarchyid = ad.Adminhierarchyid,
                              Adminhierarchysyscode = ad.Adminhierarchysyscode,
                              Adminhierarchyshortdesc = ad.Adminhierarchyshortdesc

                          }).ToListAsync();
        }

        public async Task<(IList<ApplicationViewModelv1>, int count)> GetApplications(BaseSearchShortParams paramsObj, int? applicationStatus)
        {
            var query = from app in _dbContext.Applications
                        join apt in _dbContext.Applicants
                        on app.ApplicantId equals apt.ApplicantId
                        where app.IsActive && !app.IsDeleted
                        orderby app.CreatedOn
                        select new ApplicationViewModelv1
                        {
                            ApplicationId = app.ApplicationId,
                            ApplicationNumber = app.ApplicationNumber,
                            ApplicantId = app.ApplicantId,
                            ApplicationDate = app.ApplicationDate,
                            ApplicationStatusId = app.ApplicationStatusId,
                            ApplicantName = app.Applicant.ApplicantName,
                            MobileNo = app.Applicant.MobileNo,
                            Email = app.Applicant.Email,
                        };

            if (applicationStatus > default(int))
            {
                query = query.Where(o => o.ApplicationStatusId.Equals(applicationStatus));
            }

            var totalRecords = await query.CountAsync();
            if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                query = _genericMethodUtility.FilterListData(query, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);

            query = _genericMethodUtility.UsePagingSortingInData(query, paramsObj.PageNo, paramsObj.PageSize, paramsObj.OrderByColumn, paramsObj.OrderBy);

            var data = await query.ToListAsync();
            return (data, totalRecords);
        }

        public async Task<IList<Application>> GetApplicationByApplicationId(int applicationId)
        {
            return await _dbContext.Applications.Where(x => x.ApplicationId == applicationId)
                .Select(x => new Application
                {
                    ApplicationId = x.ApplicationId,
                    ApplicationNumber = x.ApplicationNumber,
                    ApplicantId = x.ApplicantId,
                    ApplicationDate = x.ApplicationDate,
                    ApplicationStatusId = x.ApplicationStatusId,
                    ConnectionTypeId = x.ConnectionTypeId,
                    OfficeSelectionId = x.OfficeSelectionId,
                    SupplyTypeId = x.SupplyTypeId,
                    PurposeSupplyId = x.PurposeSupplyId,
                    LoadTypeId = x.LoadTypeId,
                    Phase = x.Phase,
                    NetMeter = x.NetMeter,
                    TariffCategoryId = x.TariffCategoryId,
                    ExistingConnectionId = x.ExistingConnectionId,
                    Applicant = new Applicant
                    {
                        ApplicantId = x.Applicant.ApplicantId,
                        Salutation = x.Applicant.Salutation,
                        ApplicantName = x.Applicant.ApplicantName,
                        Gender = x.Applicant.Gender,
                        MobileNo = x.Applicant.MobileNo,
                        AlternateMobileNo = x.Applicant.AlternateMobileNo,
                        Email = x.Applicant.Email,
                        UniqueIDType = x.Applicant.UniqueIDType,
                        UniqueIDNumber = x.Applicant.UniqueIDNumber,
                        NearestConsumerId = x.Applicant.NearestConsumerId,
                        ApplicantAddresses = x.Applicant.ApplicantAddresses,
                    },
                    ApplicationDocuments = x.ApplicationDocuments,
                    ApplicationStatus = x.ApplicationStatus
                }).ToListAsync();
        }

        public async Task<Application> GetApplicationByApplicationIdV2(long ApplicaitonId)
        {

            var result = await _dbContext.Applications
                                   .FirstOrDefaultAsync(a => a.ApplicationId == ApplicaitonId);
            return result!;
        }
    }
}

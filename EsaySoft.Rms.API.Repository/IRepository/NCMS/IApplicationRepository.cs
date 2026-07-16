using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.NCMS
{
    public interface IApplicationRepository : IRepository<Application>
    {
        Task<IList<Lookup>> GetLookupByLookupCategory(string type);
        Task<IList<string>> GetNearestConsumerId(string? consumerid);
        Task<IList<Country>> GetCountryNames(string? countryText);
        Task<IList<State>> GetStatesNames(string? stateText, int countryId);
        Task<IList<City>> GetCityNames(string? cityText, int stateId);
        Task<IList<Street>> GetStreetNames(string? StreetText, int cityId);
        Task<IList<AdminHierarchyViewModel>> GetOfficeSelectionByConsumerId(long consumerId);
        Task<(IList<ApplicationViewModelv1>, int count)> GetApplications(BaseSearchShortParams paramsObj, int? applicationStatus);
        Task<IList<Application>> GetApplicationByApplicationId(int applicationId);
        Task<Application> GetApplicationByApplicationIdV2(long applicationId);        
    }
}

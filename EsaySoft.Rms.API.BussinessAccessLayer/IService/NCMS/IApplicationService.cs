using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;


namespace EsaySoft.Rms.API.Service.IService.NCMS
{
    public interface IApplicationService
    {
        //Task<BaseViewModel> SaveNewApplication(NewApplicationViewModel newapplicationVM);
        Task<long> SaveNewApplication(ApplicationViewModel applicationViewModel, ApplicationDocuments applicationDocuments);
        Task<IList<LookupViewModel>> GetLookupByLookupCategory(string type);
        Task<IList<string>> GetNearestConsumerId(string? consumerid);
        Task<IList<CountryViewModel>> GetCountryNames(string? countryText);
        Task<IList<StateViewModel>> GetStatesNames(string? stateText, int countryId);
        Task<IList<CityViewModel>> GetCityNames(string? cityText, int stateId);
        Task<IList<StreetViewModel>> GetStreetNames(string? StreetText, int cityId);
        Task<IList<AdminHierarchyViewModel>> GetOfficeSelectionByConsumerId(long consumerId);
        Task<(IList<ApplicationViewModelv1>, int count)> GetApplications(BaseSearchShortParams paramsObj, string? applicationStatus = null);
        Task<IList<ApplicationViewModel>> GetApplicationByApplicationId(int applicationId);
        Task<int> ApplicationStatusChange(ApplicationStatusViewModel applicationStatusViewModel);
        Task<long> ServiceVerificationStatusChange(ApplicationStatusViewModel applicationStatusViewModel);
        Task<long> FieldInspectionStatusChange(ApplicationStatusViewModelV2 applicationStatusv2ViewModel);

    }
}

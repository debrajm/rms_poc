using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IAdminHierarchyService
    {
        Task<BaseViewModel> SaveAdminHierarchy(AdminHierarchyViewModel adminhierarchyviewmodel);
        Task<IList<AdminHierarchyViewModel>> GetAllAdminHierarchy();
        Task<AdminHierarchyViewModel> GetAdminHierarchyById(int adminHierarchyId);
        Task<BaseViewModel> DeleteAdminHierarchy(int adminHierarchyId, int loggedInUser);
        Task<IList<AdminHierarchyViewModel>> GetAdminHierarchicalData(string type);
        Task<IList<AdminHierarchyViewModel>> GetAllAdminHierarchyForConsumer(int admhieid);
        Task<List<AdminHierarchyViewModel>> GetAdminHierarchiesAsync(int lookupType, int? parentId);
        Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserAllAdminHierarchy();

        Task<IList<int>> GetLowestNodeIdsForParentsAsync(IList<int> parentAdminHierarchyIds); 
        Task<IList<AdminHierarchyViewModel>> GetAdminHierarchiesByNomenclatureId(int nomenclatureId);
        Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserLowestLevelAdminHierarchy(int totalLevelNo);
        Task<List<ConsumerAdminHierarchyViewModel>> GetAdminHierarchyByProcessGroupIdAsync(int processGroupId);
        Task<(bool Success, string Message)> UploadOfficeConfigurationFromCSV(IFormFile file);
    }
}

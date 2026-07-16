using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IAdminHierarchyRepository : IRepository<Adminhierarchy>
    {
        AdminHierarchyViewModel GetAdminHierarchyById(int adminHierarchyId);
        Task<IList<AdminHierarchyViewModel>> GetAllAdminHierarchy();
        Task<Adminhierarchy?> GetById(int adminHierarchyId);
        IList<AdminHierarchyViewModel> GetAdminHierarchicalData(string type);
        Task<int> GetIdByCodeAsync(string code);
        Task<IList<AdminHierarchyViewModel>> GetAdminHierarchicalDataAll();
        IList<AdminHierarchyViewModel> GetAllAdminHierarchyForConsumer(int admhieid);
        Task<int> CheckAdminHierarchyId(int adminHierarchyId);
        Task<int> CheckAdminHierarchyCodeExistance(int admhieid, string hierarchyCode);
        Task<AdminhierarchyContact> GetAdminhierarchyContactById(int adminhierarchyContactId);
        Task<List<AdminHierarchyViewModel>> GetAdminHierarchiesAsync(int lookupType, int? parentId);
        Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserAllAdminHierarchy(int userId);
        Task<IList<int>> GetLowestNodeIdsForParentsAsync(IList<int> parentAdminHierarchyIds);
        Task<IList<AdminHierarchyViewModel>> GetAdminHierarchiesByNomenclatureId(int nomenclatureId);
        Task<IList<AdminHierarchyUserViewModel>> GetCurrentUserLowestLevelAdminHierarchy(int userId, int totalLevelNo);
        Task<List<ConsumerAdminHierarchyViewModel>> GetAdminHierarchyByProcessGroupIdAsync(int processGroupId);
        Task<List<AdminHierarchyUserViewModel>> GetAllParentAdminHierarchyListById(int adminHierarchyId);
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IHierarchyNomenclatureRepository : IRepository<Hierarchynomenclature>
    {
        IList<HierarchyNomenclatureViewModel> GetAllHierarchyNomenclature(BaseSearchShortParams paramsObj);
        HierarchyNomenclatureViewModel GetHierarchyNomenclatureById(int hierarchyNomenclatureId);
        IList<HierarchyNomenclatureViewModel> GetHierarchyNomenclatureParentId();
        Task<int> CheckHiererchySysCodeExistance(int hierarchyId, string hierarchyCode);
        IList<Lookup> BindTypeDropdownWithLookupCategory(string type);
        IList<HierarchyNomenclatureViewModel> GetAllChildByHierarchyId(int hierarchyNomenclatureId);
        Task<HierarchyNomenclatureViewModel> GetHierarchyNomenclatureParentName(int adminHierarchyId);
        Task<IList<HierarchyNomenclatureViewModel>> GetHierarchyNomenclatureData();
    }
}

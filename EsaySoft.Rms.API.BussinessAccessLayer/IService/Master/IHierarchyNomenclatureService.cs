using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;


namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IHierarchyNomenclatureService
    {
        Task<BaseViewModel> SaveHierarchyNomenclature(HierarchyNomenclatureViewModel hierarchynomenclatureviewmodel);
        Task<IList<HierarchyNomenclatureViewModel>> GetAllHierarchyNomenclature(BaseSearchShortParams paramsObj);
        Task<HierarchyNomenclatureViewModel> GetHierarchyNomenclatureById(int hierarchyNomenclatureId);
        Task<IList<HierarchyNomenclatureViewModel>> GetHierarchyNomenclatureParentId();
        Task<IList<Lookup>> BindTypeDropdownWithLookupCategory(string type);
        Task<BaseViewModel> DeleteHierarchyNomenclature(int hierarchyId, int loggedInUser);
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface INetworkHierarchyNomenclatureService
    {
        Task<IList<NetworkHierarcyNomenclatureViewModel>> GetAllNetworkHierarchyNomenclature(BaseSearchShortParams paramsObj);
        Task<NetworkHierarcyNomenclatureViewModel> GetNetworkHierarchyNomenclatureById(int networkhierarchyNomenclatureId);
        Task<BaseViewModel> SaveNetworkHierarchyNomenclature(NetworkHierarcyNomenclatureViewModel NetworkHierarchyVM);
        Task<BaseViewModel> DeleteNetworkHierarchyNomenclature(int hierarchyId, int loggedInUser);
        Task<IList<NetworkHierarcyNomenclatureViewModel>> GetNetworkHierarchyNomenclatureParentId();
    }
}

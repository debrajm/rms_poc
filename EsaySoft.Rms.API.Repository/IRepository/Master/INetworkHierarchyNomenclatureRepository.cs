using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface INetworkHierarchyNomenclatureRepository :IRepository<NetworkHierarchynomenclature>
    {
        IList<NetworkHierarcyNomenclatureViewModel> GetAllNetworkHierarchyNomenclature(BaseSearchShortParams paramsObj);
        NetworkHierarcyNomenclatureViewModel GetNetworkHierarchyNomenclatureById(int networkNomenclatureId);
        Task<int> CheckNetworkHierarchyCodeExistance(int NetworkhierarchyID, string sysCode);
        IList<NetworkHierarcyNomenclatureViewModel> GetNetworkHierarchyNomenclatureParentId();
        IList<NetworkHierarcyNomenclatureViewModel> GetNetworkHierarchyNomenclatureData();
    }
}

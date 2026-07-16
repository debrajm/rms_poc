using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ISupplyTypeService
    {

        Task<IList<SupplyTypeViewModel>> GetAllSupplyType(BaseSearchShortParams paramsObj);
        Task<SupplyTypeViewModel> GetDetailsSupplyTypeById(int supplytypeId);
        Task<IList<SupplyTypeViewModel>> GetAllSupplyTypes();
        Task<BaseViewModel> SaveSupplyType(SupplyTypeViewModel supplyTypeVM);
        Task<BaseViewModel> DeleteSupplyType(int supplyTypeId, int loggedInUser);
    }
}

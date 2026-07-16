using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ISupplyTypeRepository : IRepository<Supplytype>
    {
        IList<SupplyTypeViewModel> GetAllSupplyType(BaseSearchShortParams paramsObj);
        SupplyTypeViewModel GetDetailsSupplyTypeById(int supplytypeId);

        Task<IList<SupplyTypeViewModel>> GetAllSupplyTypes();

        Task<int> CheckSupplyTypeCodeExistence(int supplytypeId, string supplytypeCode);

        Task<int> GetIdBySysCode(string sysCode);
    }
}

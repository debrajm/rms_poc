using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ITODSetupRepository : IRepository<TODSetup>
    {
        Task<(List<TODSetupDataViewModel>, int)> GetAllTODSetup(BaseSearchShortParams paramsObj);
        Task<TODSetupViewModel> GetTODSetupById(int id);

        Task<TODSetup> GetById(int id);
    }
}

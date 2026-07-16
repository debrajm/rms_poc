using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IStreetRepository: IRepository<Street>
    {
        Task<Street?> GetById(int id);
        Task<List<Street>> GetAllStreets();
        Task<(List<LocationViewModel> list, int total)> GetLocations(BaseSearchShortParams searchParam);
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ICityRepository : IRepository<City>
    {
        Task<City> GetById(int id);
        Task<List<City>> GetAllCities();
    }
}

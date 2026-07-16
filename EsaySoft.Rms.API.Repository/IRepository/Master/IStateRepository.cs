using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IStateRepository : IRepository<State>
    {
        Task<State> GetById(int id);
        Task<List<State>> GetAllStates();
    }
}

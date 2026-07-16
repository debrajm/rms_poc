using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Jobs;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;
namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface ITemptransbillarchivalRepository : IRepository<TemptransbillArchival>
    {
        //Task<long> InsertTemptransbillarchival (TemptransbillArchival temptransbill);
    }
}

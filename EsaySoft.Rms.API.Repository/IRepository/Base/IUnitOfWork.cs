using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Master;

namespace EsaySoft.Rms.API.Repository.IRepository.Base
{
    public interface IUnitOfWork
    {
        IRepository<Tariffcategory> tariffcategoryRepository { get; }
        IRepository<Rateslab> rateSlabRepository { get; }
        IRepository<Tariffcomponent> tariffcomponentRepository { get; }
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
        Task SaveAsync();
    }
}

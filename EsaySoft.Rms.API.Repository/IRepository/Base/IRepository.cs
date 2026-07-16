using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Base
{
    public interface IRepository<T> where T : BaseEntityModel
    {
        Task<IEnumerable<T>> GetAll(); // Task is a type that represents an asynchronous operation that can return a value

        void Add(T entity); // returns true if successful

        void AddRange(IEnumerable<T> entities);

        Task<bool> Delete(int id);

        void Update(T entity);

        void UpdateRange(IEnumerable<T> entities);

        Task Save();
        Task<bool> DeleteAll();

        /// <summary>
        /// Perform bulk insert or update for the provided entities using batching.
        /// Implementations should use an efficient bulk API (EFCore.BulkExtensions) to avoid per-entity round trips.
        /// </summary>
        Task BulkInsertOrUpdateAsync(IEnumerable<T> items, int batchSize = 500, CancellationToken cancellationToken = default);
        Task BulkInsertAsync<T>(List<T> items, int batchSize) where T : class;
        Task BulkUpdateAsync<T>(List<T> items, int batchSize) where T : class;
        Task BulkUpdateAsync<T>(List<T> items, BulkConfig config) where T : class;
    }
}

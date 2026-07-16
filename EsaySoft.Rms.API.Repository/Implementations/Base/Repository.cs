using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Base;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Base
{
    public class Repository<T> : IRepository<T> where T : BaseEntityModel
    {
        private readonly EsaysoftRmsContext _db;
        internal DbSet<T> dbSet;

        public Repository(EsaysoftRmsContext db)
        {
            _db = db;
            dbSet = _db.Set<T>();
        }

        public virtual void Add(T entity)
        {
            if (entity is BaseEntity baseEntity)
            {
                baseEntity.IsActive = true;
                baseEntity.IsDeleted = false;
            }
            entity.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            dbSet.Add(entity);
        }

        public virtual void AddRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
            {
                if (entity is BaseEntity baseEntity)
                {
                    baseEntity.IsActive = true;
                    baseEntity.IsDeleted = false;
                }
                entity.CreatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            }
            dbSet.AddRange(entities);
        }

        public virtual async Task<IEnumerable<T>> GetAll()
        {
            return await dbSet.ToListAsync();

        }

        public virtual async Task<bool> Delete(int id)
        {
            var entity = await dbSet.FindAsync(id);
            if (entity != null)
            {
                dbSet.Remove(entity);
                return true;
            }
            else
            {
                return false;
            }
        }
        public virtual void Update(T entity)
        {
            entity.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            dbSet.Update(entity);
        }

        public async Task Save()
        {
            await _db.SaveChangesAsync();

        }

        public virtual async Task<bool> DeleteAll()
        {
            dbSet.RemoveRange(dbSet);
            await Save();
            return true;
        }

        public virtual void UpdateRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
            {
                entity.UpdatedOn = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);
            }
        }

        /// <summary>
        /// Generic bulk insert or update using EFCore.BulkExtensions.
        /// - Sets CreatedOn for new items and UpdatedOn for all items to UTC now.
        /// - Sets BaseEntity flags (IsActive, IsDeleted) when applicable.
        /// - Processes items in batches configured by batchSize.
        /// </summary>
        public virtual async Task BulkInsertOrUpdateAsync(IEnumerable<T> items, int batchSize = 500, CancellationToken cancellationToken = default)
        {
            var list = items?.ToList();
            if (list == null || !list.Any())
                return;

            var utcNow = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc);

            foreach (var entity in list)
            {
                if (entity is BaseEntity baseEntity)
                {
                    baseEntity.IsActive = true;
                    baseEntity.IsDeleted = false;
                }

                // If CreatedOn not set, set it (treat as new). Always update UpdatedOn.
                if (entity.CreatedOn == default)
                    entity.CreatedOn = utcNow;

                entity.UpdatedOn = utcNow;
            }

            var bulkConfig = new BulkConfig
            {
                PreserveInsertOrder = true,
                SetOutputIdentity = false,
                BatchSize = batchSize,
            };

            await _db.BulkInsertOrUpdateAsync(list, bulkConfig, cancellationToken: cancellationToken);
        }

        public async Task BulkInsertAsync<T>(List<T> items, int batchSize) where T : class
        {
            var config = new BulkConfig
            {
                BatchSize = batchSize,
                SetOutputIdentity = true
            };

            await _db.BulkInsertAsync(items, config);
        }

        public async Task BulkUpdateAsync<T>(List<T> items, int batchSize) where T : class
        {
            var config = new BulkConfig
            {
                BatchSize = batchSize
            };
            await _db.BulkUpdateAsync(items, config);
        }

        public async Task BulkUpdateAsync<T>(List<T> items, BulkConfig config) where T : class
        {
            if (items == null || !items.Any())
                return;

            await _db.BulkUpdateAsync(items, config);
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using EsaySoft.Rms.API.Repository.IRepository.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace EsaySoft.Rms.API.Repository.Implementations.Base
{
    public class UnitOfWork : IUnitOfWork //, IDisposable
    {
        private EsaysoftRmsContext _context;
        private IDbContextTransaction? _transaction;
        private readonly ILogger _logger;
        public IRepository<Tariffcategory> tariffcategoryRepository { get; }
        public IRepository<Rateslab> rateSlabRepository { get; }
        public IRepository<Tariffcomponent> tariffcomponentRepository { get; }
        public UnitOfWork(EsaysoftRmsContext context, ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger("logs");
            _context = context;
            tariffcategoryRepository = new Repository<Tariffcategory>(_context);
            rateSlabRepository = new Repository<Rateslab>(_context);
            tariffcomponentRepository = new Repository<Tariffcomponent>(_context);

        }
        public async Task BeginTransactionAsync()
        {
            if (_transaction == null)
                _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if (_transaction != null)
            {
                await _context.SaveChangesAsync();
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}

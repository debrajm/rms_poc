using EFCore.BulkExtensions;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;


namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ErrorLogInfoRepository : Repository<ErrorLogInfo>, IErrorLogInfoRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        
        public ErrorLogInfoRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task BulkInsertAsync(List<ErrorLogInfo> errorLogInfos)
        {
            await _dbContext.BulkInsertAsync(errorLogInfos);
        }

        public async Task<int> GetTotalErrorCount()
        {
            return await _dbContext.ErrorLogInfos.CountAsync();
        }

    }
}

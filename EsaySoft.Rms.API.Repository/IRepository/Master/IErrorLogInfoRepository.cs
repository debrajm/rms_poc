using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IErrorLogInfoRepository : IRepository<ErrorLogInfo>
    {
        Task BulkInsertAsync(List<ErrorLogInfo> errorLogInfos);
        Task<int> GetTotalErrorCount();

    }
}

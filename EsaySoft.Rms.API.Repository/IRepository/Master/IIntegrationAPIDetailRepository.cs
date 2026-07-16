using EsaySoft.Rms.API.DataAccessLayer.Models.Master;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IIntegrationAPIDetailRepository
    {
        Task<IntegrationAPIDetail?> GetDataByIntegrationCodeAsync(string integrationCode);
    }
}

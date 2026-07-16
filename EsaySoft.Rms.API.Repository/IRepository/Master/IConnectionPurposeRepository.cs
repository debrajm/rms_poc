using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IConnectionPurposeRepository : IRepository<ConnectionPurpose>
    {
        Task<(List<ConnectionPurposeViewModel> dataList, int totalRecords)> GetAllConsumerPurposesAsync(BaseSearchShortParams searchParams);
        Task<ConnectionPurposeViewModel> GetConsumerPurposeById(int id);
        Task<ConnectionPurpose> GetById(int id);
        Task<List<ConnectionPurpose>> GetAllConsumerPurposes();
        Task<bool> VerifyConnectionPurposeCode(string code, int id);
        Task<bool> VerifyConnectionPurposeShortDescription(string shortDescription, int id);
    }
}

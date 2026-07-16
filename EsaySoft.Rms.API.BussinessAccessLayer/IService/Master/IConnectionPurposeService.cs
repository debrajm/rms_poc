using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IConnectionPurposeService
    {
        Task<BaseViewModel> SaveConsumerPurposeData(ConnectionPurposeViewModel model);
        Task<(List<ConnectionPurposeViewModel> dataList, int totalRecords)> GetAllConsumerPurposesAsync(BaseSearchShortParams searchParams);
        Task<ConnectionPurposeViewModel> GetConsumerPurposeById(int id);
        Task<BaseViewModel> DeleteConsumerPurposeById(int bankId);
    }
}

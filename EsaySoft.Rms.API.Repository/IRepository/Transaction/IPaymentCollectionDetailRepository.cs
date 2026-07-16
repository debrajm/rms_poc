using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface IPaymentCollectionDetailRepository : IRepository<PaymentcollectionDetail>
    {
        Task<(List<ChequeClearDataViewModel>, int totalRecords)> GetChequeClearDataViewsAsync(CheueClearSearchParam searchParams);

        Task<List<PaymentcollectionDetail>> GetPaymentCollectionDetailData(List<long> ids);
    }
}

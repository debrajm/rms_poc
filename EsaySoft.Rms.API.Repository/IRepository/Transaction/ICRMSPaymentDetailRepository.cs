using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface ICRMSPaymentDetailRepository : IRepository<CRMSPaymentDetail>
    {
        Task<List<CRMSPaymentDetail>> GetPaymentDetailsByPaymentInfoId(int paymentInfoId);

        Task<CRMSPaymentDetail> GetPaymentDetailById(long id);

    }
}

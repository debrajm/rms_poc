using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IPaymentprecedenceRepository : IRepository<Paymentprecedence>
    {
        Task<Paymentprecedence> GetById(int paymentPrecedenceid);
        Task<List<Paymentprecedence>> GetPaymentprecedences(int tariffCategoryId);

        Task<List<PaymentPrecedenceViewModel>> GetPaymentSequenceByCategoryId(int tariffCategoryId);
    }
}
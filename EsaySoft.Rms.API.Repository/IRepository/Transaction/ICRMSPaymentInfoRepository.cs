using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Transaction
{
    public interface ICRMSPaymentInfoRepository : IRepository<CRMSPaymentInfo>
    {
        Task<CRMSPaymentInfo> GetDemandNoteDetailByApplicationNo(string applicationNo);

        Task<List<CRMSPaymentInfo>> GetPendingDemandNotePaymentInfo();

        Task<CRMSPaymentInfoViewModel> GetNewConnectioNDemandPaymentInfo(long crmPaymentInfoId, string userName);

        Task<List<CRMSPaymentInfo>> GetCRMSPaymentsByIds(List<long> ids);

        Task<CRMSPaymentInfo> GeDemandNotetById(int id);

        Task<bool> IsDemandNoteExist(string applicationNo, int serviceRequestNo);

        Task<ServiceRequestDemandStatusUpdateModel> GetServiceRequestDemandData(long crmPaymentInfoId, string userName);
    }
}

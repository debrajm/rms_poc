using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface ICRMSPaymentProcessService
    {
        Task<CRMSPaymentInfoViewModel> GetDemandNoteDetailByApplicationNo(string applicationNo);

        Task<List<CRMSPaymentInfoViewModel>> GetPendingDemandNotePaymentInfo();

        Task<BaseViewModel> SaveCRMSPaymentCollection(CRMSPaymentDetailViewModel paymentCollectionViewModel);

        Task<BaseViewModel> SaveCRMSDemandNoteData(List<CRMSPaymentInfoViewModel> demandnoteInfoViewModels);

        Task<BaseViewModel> UpdateCRMSPaymentInfoSyncStatus(List<CRMSPaymentInfoViewModel> paymentInfoViewModels);

        Task<string> GetDemandNoteReceiptHtml(long receiptId);
    }
}

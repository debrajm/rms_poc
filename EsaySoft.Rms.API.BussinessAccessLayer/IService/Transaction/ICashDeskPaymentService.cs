using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface ICashDeskPaymentService
    {
        Task<CashDeskDetailsViewModel?> GetCashDeskDetailsByConsumerNo(string? consumerNo, string? billNo);
        Task<CashDeskResponseViewModel> SaveCashDeskPaymentAsync(CashDeskPaymentViewModel cashDeskPaymentViewModel);

        Task<(List<ChequeClearDataViewModel>, int totalRecords)> GetChequeClearDataViewsAsync(CheueClearSearchParam searchParams);

        Task<BaseViewModel> SaveAllChequeClearEntryByParams(CheueClearSearchParam searchParams);
        Task<BaseViewModel> SaveAllChequeClearEntry(List<ChequeClearDataViewModel> chequeClearDataViewModels);
    }
}
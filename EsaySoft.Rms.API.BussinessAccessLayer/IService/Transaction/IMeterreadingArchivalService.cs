using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.Service.IService.Transaction
{
    public interface IMeterreadingArchivalService
    {
        Task<BaseViewModel> SaveMeterreadingArchival(long iConsumerId, int iFinYear, int iFinYearMonth, string sCancelReason, int iCancelReasonId);
    }
}

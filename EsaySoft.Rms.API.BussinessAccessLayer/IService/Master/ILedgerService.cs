using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ILedgerService
    {
        Task<BaseViewModel> SaveLedger(LedgerViewModel ledgerviewmodel);
        Task<List<LedgerViewModel>> GetLedgers();
        Task<(List<LedgerViewModel> ledgers, int total)> GetAllLedgerByParam(BaseSearchShortParams paramsObj);
        Task<LedgerViewModel> GetLedgerById(int ledgerId);
        Task<BaseViewModel> DeleteLedger(int ledgerId, int loggedInUser);
        Task<(bool Success, string Message)> UploadLedgerCSV(IFormFile file);

        Task<IList<LedgerViewModel>> GetAllLedgerHeads(BaseSearchShortParams paramsObj);

        Task<IList<LedgerViewModel>> GetAllSubLedgerHeads(BaseSearchShortParams paramsObj, long? LedgerId);
    }
}

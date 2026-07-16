using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface IBankService
    {
        Task<BaseViewModel> SaveBankData(BankViewModel model);
        Task<BankViewModel> GetBankDataById(int bankId);
        Task<(List<BankViewModel> bankList, int totalRecords)> GetAllBanksAsync(BaseSearchShortParams searchParams);
        Task<BaseViewModel> DeleteBankById(int bankId);
        Task<(bool Success, string Message)> UploadBankMasterFromCsv(IFormFile file);
    }
}

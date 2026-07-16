using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IBankRepository : IRepository<Bank>
    {
        Task<(List<BankViewModel> bankList, int totalRecords)> GetAllBanksAsync(BaseSearchShortParams searchParams);
        Task<BankViewModel> GetBankById(int id);
        Task<Bank> GetById(int id);
        Task<List<Bank>> GetAllBanks();
        Task<bool> VerifyBankSysCode(string sysCode, int id);
        Task<bool> VerifyBankIFSCCode(string ifscCode, int id);
    }
}

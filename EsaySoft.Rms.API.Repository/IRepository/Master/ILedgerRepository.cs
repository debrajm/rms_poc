using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ILedgerRepository : IRepository<Ledger>
    {
        LedgerViewModel GetLedgerById(int ledgerId);
        Task<List<Ledger>> GetLedgers();
        Task<(List<Ledger> ledgers, int total)> GetAllLedgerByParam(BaseSearchShortParams paramsObj);
        Task<Ledger> GetById(int ledgerId);
        IList<LedgerViewModel> GetAllLedgerHeads(BaseSearchShortParams paramsObj);
        IList<LedgerViewModel> GetAllSubLedgerHeads(BaseSearchShortParams paramsObj, long? LedgerId);
        Task<int> ExsistLedgerCode(long ledgerId, string lCode);
    }
}

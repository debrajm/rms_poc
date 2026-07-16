using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface IRateSlabRepository : IRepository<Rateslab>
    {
        IList<RateSlabViewModel> GetAllRateSlab(BaseSearchShortParams paramsObj);
        RateSlabViewModel GetRateSlabById(int rateSlabId);
        IList<RateSlabViewModel> GetAllRateSlabUntagg(BaseSearchShortParams paramsObj);

        Task<int> CheckRateSlabExist(string code, int rateSlabId);
        List<RateSlabDetailViewModel> GetRateSlabDtlRecordsByRateSlabID(int rateslabId);
    }
}

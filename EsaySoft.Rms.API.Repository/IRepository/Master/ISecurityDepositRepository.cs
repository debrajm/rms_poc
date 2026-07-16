using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Base;

namespace EsaySoft.Rms.API.Repository.IRepository.Master
{
    public interface ISecurityDepositRepository : IRepository<SecurityDeposit>
    {
        Task<(List<SecurityDepositViewModel>, int)> GetSecurityDeposits(BaseSearchShortParams searchParams);
        Task<SecurityDepositViewModel> GetSecurityDepositById(int id);
        Task<SecurityDeposit> GetById(int id);
        Task<bool> HasOverlappingDateRange(int tariffId, int supplyTypeId, DateTime fromDate, DateTime? toDate, int? excludeId = null);
    }
}

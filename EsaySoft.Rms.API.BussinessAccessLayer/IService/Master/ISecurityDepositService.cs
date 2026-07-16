using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;

namespace EsaySoft.Rms.API.Service.IService.Master
{
    public interface ISecurityDepositService
    {
        Task<(List<SecurityDepositViewModel>, int)> GetSecurityDeposits(BaseSearchShortParams searchParams);

        Task<SecurityDepositViewModel> GetSecurityDepositById(int id);

        Task<BaseViewModel> SaveSecurityDeposit(SecurityDepositViewModel model);

        Task<BaseViewModel> DeleteSecurityDeposit(int securityDepositId);
    }
}

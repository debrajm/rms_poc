using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class TariffPlanWiseMinPayAmountRepository : Repository<TariffPlanWiseMinPayAmount>, ITariffPlanWiseMinPayAmountRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public TariffPlanWiseMinPayAmountRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<TariffPlanWiseMinPayAmount> GetTariffPlanWiseMinPayAmountByTariffCategoryId(int tariffCategoryId)
        {
            var _data = await _dbContext.TariffPlanWiseMinPayAmounts.FirstOrDefaultAsync(x => x.TariffCategoryId == tariffCategoryId);

            return _data;
        }

        public async Task<TariffPlanWiseMinPayAmount> GetTariffPlanWiseMinPayAmountById(long id)
        {
            var _data = await _dbContext.TariffPlanWiseMinPayAmounts.FirstOrDefaultAsync(x => x.TariffPlanWiseMinPayAmountId == id);
            return _data;
        }
    }
}

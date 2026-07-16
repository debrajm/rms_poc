using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class RebateTariffPlanMappingRepository : Repository<RebateTariffPlanMapping>, IRebateTariffPlanMappingRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public RebateTariffPlanMappingRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<IList<RebateTariffPlanMappingViewModel>> GetRebateTariffPlanMappingByTariffPlanId(long id)
        {
            if (id > 0)
            {
                var rebateconsumermapping = await (from r in _dbContext.RebateTariffPlanMappings
                                                   where r.IsDeleted == false && r.IsActive == true
                                                   && r.TariffCategoryId == id
                                                   select new RebateTariffPlanMappingViewModel()
                                                   {
                                                       RebateTariffPlanMappingId = r.RebateTariffPlanMappingId,
                                                       RebateId = r.RebateId,
                                                       TariffCategoryId = r.TariffCategoryId,
                                                       RebateStartMonthId = r.RebateStartMonthId,
                                                       RebateEndMonthId = r.RebateEndMonthId
                                                   }).ToListAsync();

                return rebateconsumermapping;
            }
            else
                return null;
        }

        public async Task<RebateTariffPlanMapping> GetById(long id)
        {
            return await _dbContext.RebateTariffPlanMappings.FirstOrDefaultAsync(x => x.RebateTariffPlanMappingId == id);
        }
    }
}

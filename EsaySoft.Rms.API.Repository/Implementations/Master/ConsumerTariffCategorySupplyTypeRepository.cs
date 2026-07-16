using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerTariffCategorySupplyTypeRepository : Repository<Consumertariffcategorysupplytype>, IConsumerTariffCategorySupplyTypeRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public ConsumerTariffCategorySupplyTypeRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        public async Task<Consumertariffcategorysupplytype> GetConsumertariffcategorysupplytypeByConsumerId(long consumerId)
        {
            return await (from c in _dbContext.Consumertariffcategorysupplytypes
                          where c.Consumerid == consumerId
                          select new Consumertariffcategorysupplytype
                          {
                              Consumertariffcategorysupplytypeid = c.Consumertariffcategorysupplytypeid,
                              Consumerid = c.Consumerid,
                              Supplytypeid = c.Supplytypeid,
                              Tariffcategoryid = c.Tariffcategoryid

                          }).FirstOrDefaultAsync();
        }

        public async Task<Dictionary<long, ConsumerSupplyInfoViewModel>> GetConsumerTariffCategorySupplyTypeAsync(List<long> consumerIds)
        {
            if (consumerIds == null || consumerIds.Count == 0)
                return new Dictionary<long, ConsumerSupplyInfoViewModel>();

            //int[] consumerIds = { 17001006, 17001008, 17001011 };

            var query =
                from csi in _dbContext.ConsumerSupplyInfos.AsNoTracking()
                join st in _dbContext.Supplytypes.AsNoTracking()
                    on csi.ConnectionTypeId equals st.Supplytypeid
                join tc in _dbContext.Tariffcategories.AsNoTracking()
                    on csi.TariffId equals tc.TariffCategoryId
                where consumerIds.Contains(csi.ConsumerId)
                select new ConsumerSupplyInfoViewModel
                {
                    ConsumerId = csi.ConsumerId,
                    ConnectionTypeDesc = st.Supplytypeshortdesc ?? string.Empty,
                    TariffCategoryDesc = tc.TariffCategoryShortDesc ?? string.Empty,
                    TariffId = csi.TariffId,
                    ConnectionTypeId = csi.ConnectionTypeId,
                    ServiceStartDate = csi.ServiceStartDate,
                    Classification = csi.Classification
                };

            var list = await query.ToListAsync();

            return list
                .GroupBy(x => x.ConsumerId)
                .ToDictionary(g => g.Key, g => g.First());
        }
    }
}
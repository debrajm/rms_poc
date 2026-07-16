using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Integration;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerSupplyInfoRepository : Repository<ConsumerSupplyInfo>, IConsumerSupplyInfoRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        public ConsumerSupplyInfoRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<ConsumerSupplyInfo?> GetByConsumerId(long consumerId)
        {
            return await _dbContext.ConsumerSupplyInfos.Include(s => s.Tariff).Where(c => c.ConsumerId == consumerId && c.IsActive == true).FirstOrDefaultAsync();
        }

        public async Task<ConsumerSupplyInfo?> GetById(long consumerSupplyInfoId)
        {
            return await _dbContext.ConsumerSupplyInfos.Where(c => c.ConsumerSupplyInfoId == consumerSupplyInfoId).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Method for getting consumer tariff details
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<Consumer360ConsumerSupplyViewModel>, int)> GetConsumer360TariffDetails(Consumer360SearchParam searchParam)
        {
            var consumers = await (from c in _dbContext.Consumers.AsNoTracking()
                                   join cs in _dbContext.ConsumerSupplyInfos.AsNoTracking() on c.Consumerid equals cs.ConsumerId
                                   join tc in _dbContext.Tariffcategories.AsNoTracking() on cs.TariffId equals tc.TariffCategoryId
                                   join lk in _dbContext.Lookups on cs.LoadTypeId equals lk.Id into lk_join
                                   from lk in lk_join.DefaultIfEmpty()
                                   join sm in _dbContext.Supplytypes.AsNoTracking() on cs.ConnectionTypeId equals sm.Supplytypeid
                                   where c.IsActive && !c.IsDeleted && !cs.IsDeleted
                                   select new Consumer360ConsumerSupplyViewModel
                                   {
                                       ConsumerNo = c.ConsumerNo,
                                       ConnectionType = sm.Supplytypelongdesc,
                                       Classification = cs.Classification,
                                       TariffCategory = tc.TariffCategoryLongDesc,
                                       TariffApplicableFrom = cs.TariffApplicableOn,
                                       SanctionLoad = cs.SanctionedLoad,
                                       ConnectionLoad = cs.ConnectedLoad,
                                       ContractDemandLoad = cs.ContractDemand,
                                       LoadType = lk != null ? lk.Longdescription : string.Empty
                                   }).ToListAsync();

            if (!string.IsNullOrEmpty(searchParam.SearchColumn))
            {
                consumers = _genericMethodUtility.FilterListData(consumers, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
            }
            int total = consumers.Count();
            consumers = _genericMethodUtility.UsePagingSortingInData(consumers, searchParam.PageNo, searchParam.PageSize, "tariffApplicableFrom", false);
            var result = consumers.Any()
                                     ? consumers
                                     : new List<Consumer360ConsumerSupplyViewModel>();

            return (result, total);
        }

        /// <summary>
        /// Method for getting consumer tariff data
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ConsumerTariffDataViewModel> GetConsumerTariffInfoByConsumerNo(string consumerNo)
        {
            var consumer = await (
                        from c in _dbContext.Consumers.AsNoTracking()
                        join cs in _dbContext.ConsumerSupplyInfos.AsNoTracking() on c.Consumerid equals cs.ConsumerId
                        join tc in _dbContext.Tariffcategories.AsNoTracking() on cs.TariffId equals tc.TariffCategoryId
                        join p in _dbContext.Persons.AsNoTracking() on c.PersonId equals p.PersonId
                        join lk in _dbContext.Lookups on cs.LoadTypeId equals lk.Id
                        join lk1 in _dbContext.Lookups on c.ConsumerStatus equals lk1.Id
                        where c.ConsumerNo == consumerNo && c.IsActive && !c.IsDeleted && cs.IsActive && !cs.IsDeleted
                        select new ConsumerTariffDataViewModel
                        {
                            ConsumerId = c.Consumerid,
                            ConsumerNo = c.ConsumerNo,
                            ConsumerName = p.FirstName + " " + p.LastName,
                            FirstName = p.FirstName,
                            LastName = p.LastName,
                            MobileNo = p.PhoneNo,
                            Email = p.EmailId,
                            TariffCategory = tc.TariffCategoryLongDesc,
                            TariffCategoryCode = tc.TariffCategorySysCode,
                            TariffCategoryId = cs.TariffId,
                            SanctionedLoad = cs.SanctionedLoad,
                            ConnectedLoad = cs.ConnectedLoad,
                            ContractDemand = cs.ContractDemand,
                            LoadTypeId = cs.LoadTypeId,
                            LoadTypeDesciption = lk.Longdescription,
                            ConsumerStatus = c.ConsumerStatus,
                            ConsumerStatusDescription = lk1.Longdescription,
                            MeterNo = c.Meterid
                        }).FirstOrDefaultAsync();

            var _consumerConnectionInfo = await _dbContext.ConsumerConnectionHistories.Where(s => s.ConsumerId == consumer.ConsumerId).OrderByDescending(s => s.FromDate).FirstOrDefaultAsync();
            if (_consumerConnectionInfo != null && _consumerConnectionInfo.Id > 0)
            {
                if (_consumerConnectionInfo.AppliedToDate == null)
                {
                    // If FromDate is in the future, set ConsumerStatusDate to FromDate + 1 day
                    consumer.ConsumerStatusDate = _consumerConnectionInfo.FromDate > DateTime.UtcNow ? _consumerConnectionInfo.FromDate.AddDays(1) : DateTime.UtcNow;
                }
                else
                {
                    consumer.ConsumerStatusDate = _consumerConnectionInfo.AppliedToDate;
                }
            }
            else
                consumer.ConsumerStatusDate = DateTime.UtcNow;

            var _reading = await _dbContext.Meterreadings.AsNoTracking()
                                .Where(m => m.Meterid == consumer.MeterNo && m.IsActive && !m.IsDeleted)
                                .OrderByDescending(m => m.Metercurrentreadingddate)
                                .FirstOrDefaultAsync();
            if (_reading != null)
                consumer.LastReadingDate = _reading.Metercurrentreadingddate;

            return consumer;
        }
    }
}

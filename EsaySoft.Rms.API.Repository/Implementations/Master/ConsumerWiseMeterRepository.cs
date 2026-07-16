using EsaySoft.Rms.API.DataAccessLayer;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerWiseMeterRepository : Repository<ConsumerWiseMeter>, IConsumerWiseMeterRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        public ConsumerWiseMeterRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method for getting consumer wise meter by id
        /// </summary>
        /// <param name="consumerWiseMeterId"></param>
        /// <returns></returns>
        public async Task<ConsumerWiseMeter?> GetById(long consumerWiseMeterId)
        {
            return await _dbContext.ConsumerWiseMeters.Where(c => c.ConsumerWiseMeterId == consumerWiseMeterId).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Method for getting consumer meter info by consumer no
        /// </summary>
        /// <param name="consumerNo"></param>
        /// <returns></returns>
        public async Task<ConsumerMeterDataInfoViewModel> GetConsumerMeterInfoByConsumerNo(string consumerNo)
        {
            var _data = await (from cwm in _dbContext.ConsumerWiseMeters
                               join c in _dbContext.Consumers on cwm.ConsumerId equals c.Consumerid
                               join p in _dbContext.Persons on c.PersonId equals p.PersonId
                               join m in _dbContext.Meters on cwm.MeterId equals m.Id
                               join lkcs in _dbContext.Lookups on c.ConsumerStatus equals lkcs.Id
                               join csi in _dbContext.ConsumerSupplyInfos on c.Consumerid equals csi.ConsumerId
                               join lkc in _dbContext.Lookups on csi.CategoryId equals lkc.Id
                               join lkp in _dbContext.Lookups on m.Phase equals lkp.Id into mPhase
                               from lkp in mPhase.DefaultIfEmpty()
                               join lkcat in _dbContext.Lookups on m.MeterCategory equals lkcat.Id into mCategory
                               from lkcat in mCategory.DefaultIfEmpty()
                               where c.ConsumerNo == consumerNo && c.IsDeleted == false && cwm.IsDeleted == false && m.IsDeleted == false
                                    && m.Status == (int)MeterStatus.INSTALLED
                               select new ConsumerMeterDataInfoViewModel
                               {
                                   ConsumerId = c.Consumerid,
                                   ConsumerNo = c.ConsumerNo,
                                   ConsumerName = c.Fullname,
                                   ConsumerAddress = p.FullAddress,
                                   ConsumerStatus = lkcs.Longdescription,
                                   ConsumerCategory = lkc.Longdescription,
                                   MeterId = m.Id,
                                   ConsumerWiseMeterId = cwm.ConsumerWiseMeterId,
                                   MeterNo = m.Meterid,
                                   MeterMake = m.Metermanufacturename,
                                   MeterPhase = lkp.Longdescription,
                                   MeterCategory = lkcat.Longdescription,
                                   MeterDigit = m.Displaydigit,
                                   MeterMF = m.MF
                               }).FirstOrDefaultAsync();

            if (_data != null)
            {
                var lastMeterReading = (from mr in _dbContext.Meterreadings
                                        where mr.Meterid == _data.MeterNo
                                        && mr.IsActive == true
                                        orderby mr.Metercurrentreadingddate descending
                                        select mr).FirstOrDefault();

                if (lastMeterReading != null)
                    _data.LastReading = lastMeterReading.Metercurrreading ?? 0;
            }           

            return _data;
        }
}
}

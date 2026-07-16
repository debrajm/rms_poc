using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerConnectionHistoryRepository : Repository<ConsumerConnectionHistory>, IConsumerConnectionHistoryRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConsumerConnectionHistoryRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method for Fetch consumer change history details
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<(List<Consumer360ConnectionHistoryViewModel>, int count)> GetConsumerConnectionHistoryDetails(Consumer360SearchParam searchParam)
        {
            var query = (from cch in _dbContext.ConsumerConnectionHistories.AsNoTracking()
                         join c in _dbContext.Consumers.AsNoTracking() on cch.ConsumerId equals c.Consumerid
                         join lk in _dbContext.Lookups.AsNoTracking() on cch.ConnectionStatusId equals lk.Id
                         where cch.ConsumerId == searchParam.ConsumerId
                         select new Consumer360ConnectionHistoryViewModel
                         {
                             ConsumerNo = c.ConsumerNo,
                             ConnectionStartDate = cch.FromDate,
                             ConnectionEndDate = cch.ToDate,
                             ConnectionStatus = lk.Longdescription,
                             RequestNo = cch.ServiceRequestNo,
                             Remarks = cch.Remarks
                         });

            if (!string.IsNullOrEmpty(searchParam.SearchColumn))
            {
                query = _genericMethodUtility.FilterListData(query, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
            }

            int total = await query.CountAsync();

            query = _genericMethodUtility.UsePagingSortingInData(query, searchParam.PageNo, searchParam.PageSize, "connectionStartDate", false);

            var result = await query.ToListAsync();

            return (result, total);
        }

        /// <summary>
        /// Method for Fetch latest consumer connection status
        /// </summary>
        /// <param name="consumerInfoId"></param>
        /// <returns></returns>
        public async Task<ConsumerConnectionHistory> GetLatestConsumerConnectionStatus(long consumerInfoId)
        {
            var _data = await _dbContext.ConsumerConnectionHistories.Where(cch => cch.ConsumerId == consumerInfoId).OrderByDescending(s => s.ToDate).FirstOrDefaultAsync();
            return _data;
        }
    }
}

using System.Linq;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.ReportDashboardView;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class ConsumerChangeHistoryRepository : Repository<ConsumerChangeHistory>, IConsumerChangeHistoryRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConsumerChangeHistoryRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method for Fetch consumer change history details
        /// </summary>
        /// <param name="searchParam"></param>
        /// <returns></returns>
        public async Task<(List<Consumer360ConsumerChangeViewModel>, int count)> GetConsumerChangeHistoryDetails(Consumer360SearchParam searchParam)
        {
            var query = from cch in _dbContext.ConsumerChangeHistories.AsNoTracking()
                        join c in _dbContext.Consumers.AsNoTracking() on cch.ConsumerId equals c.Consumerid
                        where cch.ConsumerId == searchParam.ConsumerId
                        select new Consumer360ConsumerChangeViewModel
                        {
                            ConsumerNo = c.ConsumerNo,
                            RequestNo = cch.RequestNo,
                            RequestDate = cch.RequestDate,
                            FieldName = cch.PropertyName,
                            OldValue = cch.OldValue,
                            NewValue = cch.ChangeValue,
                            ChangeDate = cch.ChangedOn,
                            ChangedBy = cch.ChangedBy
                        };

            if (!string.IsNullOrEmpty(searchParam.SearchColumn))
            {
                query = _genericMethodUtility.FilterListData(query, searchParam.SearchColumn, searchParam.SearchText.ToLower(), searchParam.SearchDataType);
            }

            int total = await query.CountAsync();

            query = _genericMethodUtility.UsePagingSortingInData(query, searchParam.PageNo, searchParam.PageSize, searchParam.OrderByColumn, searchParam.OrderBy);

            var result = await query.ToListAsync();

            return (result, total);
        }
    }
}
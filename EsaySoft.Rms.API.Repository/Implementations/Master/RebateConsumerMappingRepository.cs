using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class RebateConsumerMappingRepository : Repository<RebateConsumerMapping>, IRebateConsumerMappingRepository
    {

        private readonly EsaysoftRmsContext _dbContext;

        private readonly IGeneticDataProcessService _genericMethodUtility;

        public RebateConsumerMappingRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public RebateConsumerMappingViewModel GetRebateConsumerMappingById(long id)
        {
            if (id > 0)
            {
                var rebateconsumermapping = (from r in _dbContext.RebateConsumerMappings
                                             where r.IsDeleted == false && r.IsActive == true
                                             && r.RebateConsumerMappingId == id
                                             select new RebateConsumerMappingViewModel()
                                             {
                                                 RebateConsumerMappingId = r.RebateConsumerMappingId,
                                                 RebateId = r.RebateId,
                                                 ConsumerId = r.ConsumerId,
                                                 RebateStartMonthId = r.RebateStartMonthId,
                                                 RebateEndMonthId = r.RebateEndMonthId,
                                                 FinancialYearDetailId = 0,
                                             }).FirstOrDefault();

                return rebateconsumermapping;
            }
            else
                return null;
        }
        public IList<RebateConsumerMappingViewModel> GetAllRebateConsumerMapping(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                List<RebateConsumerMappingViewModel> lstrebatemaster = (from r in _dbContext.RebateConsumerMappings
                                                                        where r.IsDeleted == false && r.IsActive == true
                                                                        orderby r.RebateConsumerMappingId descending
                                                                        select new RebateConsumerMappingViewModel()
                                                                        {
                                                                            RebateConsumerMappingId = r.RebateConsumerMappingId,
                                                                            RebateId = r.RebateId,
                                                                            ConsumerId = r.ConsumerId,
                                                                            RebateStartMonthId = r.RebateStartMonthId,
                                                                            RebateEndMonthId = r.RebateEndMonthId,
                                                                            FinancialYearDetailId = 0,
                                                                        }).ToList();

                if (lstrebatemaster != null && lstrebatemaster.Count > 0)
                {

                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        lstrebatemaster = _genericMethodUtility.FilterListData(lstrebatemaster, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }

                    int totPage = lstrebatemaster.Count();

                    lstrebatemaster = _genericMethodUtility.UsePagingSortingInData(lstrebatemaster, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    lstrebatemaster.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return lstrebatemaster;
            }
            else
                return null;
        }

        public IList<RebateConsumerMappingViewModel> GetRebateConsumerMappingByRebateId(long id)
        {
            if (id > 0)
            {
                var rebateconsumermapping = (from r in _dbContext.RebateConsumerMappings
                                             where r.IsDeleted == false && r.IsActive == true
                                             && r.RebateId == id
                                             select new RebateConsumerMappingViewModel()
                                             {
                                                 RebateConsumerMappingId = r.RebateConsumerMappingId,
                                                 RebateId = r.RebateId,
                                                 ConsumerId = r.ConsumerId,
                                                 RebateStartMonthId = r.RebateStartMonthId,
                                                 RebateEndMonthId = r.RebateEndMonthId,
                                                 FinancialYearDetailId = 0
                                             }).ToList();

                return rebateconsumermapping;
            }
            else
                return null;
        }
    }

}


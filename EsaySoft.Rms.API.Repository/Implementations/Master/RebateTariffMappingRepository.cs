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
    public class RebateTariffMappingRepository : Repository<RebateTariffMapping>, IRebateTariffMappingRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        public RebateTariffMappingRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<RebateTariffMappingViewModel> GetRebateTariffMappingById(long id)
        {
            if (id > 0)
            {
                var rebateconsumermapping = await (from r in _dbContext.RebateTariffMappings
                                                   where r.IsDeleted == false && r.IsActive == true
                                                   && r.RebateTariffMappingId == id
                                                   select new RebateTariffMappingViewModel()
                                                   {
                                                       RebateTariffMappingId = r.RebateTariffMappingId,
                                                       RebateId = r.RebateId,
                                                       TariffComponentId = r.TariffComponentId,
                                                       TariffCategoryId = r.TariffCategoryId,
                                                       RebateStartMonthId = r.RebateStartMonthId,
                                                       RebateEndMonthId = r.RebateEndMonthId
                                                   }).FirstOrDefaultAsync();

                return rebateconsumermapping;
            }
            else
                return null;
        }

        public async Task<IList<RebateTariffMappingViewModel>> GetAllRebateTariffMapping(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                List<RebateTariffMappingViewModel> lstrebatemaster = await (from r in _dbContext.RebateTariffMappings
                                                                            where r.IsDeleted == false && r.IsActive == true
                                                                            orderby r.RebateTariffMappingId descending
                                                                            select new RebateTariffMappingViewModel()
                                                                            {
                                                                                RebateTariffMappingId = r.RebateTariffMappingId,
                                                                                RebateId = r.RebateId,
                                                                                TariffComponentId = r.TariffComponentId,
                                                                                TariffCategoryId = r.TariffCategoryId,
                                                                                RebateStartMonthId = r.RebateStartMonthId,
                                                                                RebateEndMonthId = r.RebateEndMonthId
                                                                            }).ToListAsync();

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

        public async Task<IList<RebateTariffMappingViewModel>> GetRebateTariffMappingByRebateId(long id)
        {
            if (id > 0)
            {
                var rebateconsumermapping = await (from r in _dbContext.RebateTariffMappings
                                                   where r.IsDeleted == false && r.IsActive == true
                                                   && r.RebateId == id
                                                   select new RebateTariffMappingViewModel()
                                                   {
                                                       RebateTariffMappingId = r.RebateTariffMappingId,
                                                       RebateId = r.RebateId,
                                                       TariffComponentId = r.TariffComponentId,
                                                       TariffCategoryId = r.TariffCategoryId,
                                                       RebateStartMonthId = r.RebateStartMonthId,
                                                       RebateEndMonthId = r.RebateEndMonthId
                                                   }).ToListAsync();

                return rebateconsumermapping;
            }
            else
                return null;
        }

        public async Task<RebateTariffMapping> GetById(long id)
        {
            if (id > 0)
            {
                var rebateconsumermapping = await (from r in _dbContext.RebateTariffMappings
                                                   where r.IsDeleted == false && r.IsActive == true
                                                   && r.RebateTariffMappingId == id
                                                   select r).FirstOrDefaultAsync();
                return rebateconsumermapping;
            }
            else
                return null;
        }
    }
}

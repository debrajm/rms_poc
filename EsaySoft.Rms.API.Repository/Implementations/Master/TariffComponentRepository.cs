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
    public class TariffComponentRepository : Repository<Tariffcomponent>, ITariffComponentRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;
        public TariffComponentRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public IList<TariffComponentViewModel> GetAllTariffComponent(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var tariffComponentViewModels = (from tcomp in _dbContext.Tariffcomponents
                                                 join lg in _dbContext.Ledgers on tcomp.LedgerId equals lg.Ledgerid
                                                 join lkp in _dbContext.Lookups on tcomp.CategoryTypeId equals lkp.Id into lkpGroup
                                                 from lkp in lkpGroup.DefaultIfEmpty()
                                                 join tod in _dbContext.TODSetups on tcomp.TODSetupId equals tod.Id into todGroup
                                                 from tod in todGroup.DefaultIfEmpty()
                                                 join lkpuom in _dbContext.Lookups on tcomp.UOMId equals lkpuom.Id into lkpuomGroup
                                                 from lkpuom in lkpuomGroup.DefaultIfEmpty()
                                                 where tcomp.IsDeleted == false && tcomp.IsActive == true
                                                 orderby tcomp.TariffComponentId descending
                                                 select new TariffComponentViewModel()
                                                 {
                                                     Tariffcomponentid = tcomp.TariffComponentId,
                                                     Tariffcomponentshortdesc = tcomp.TariffComponentShortDesc,
                                                     Tariffcomponentlongdesc = tcomp.TariffComponentLongDesc,
                                                     Tariffcomponentsyscode = tcomp.TariffComponentSysCode,
                                                     Serviceid = tcomp.ServiceId,
                                                     SubLedgerId = tcomp.SubLedgerId,
                                                     IsTODApply = tcomp.IsTODApply,
                                                     LedgerId = tcomp.LedgerId,
                                                     LedgerDesc = lg.Ledgershortdesc,
                                                     CategoryTypeId = tcomp.CategoryTypeId,
                                                     CategoryTypeDesc = lkp.Longdescription,
                                                     TODSetupId = tcomp.TODSetupId,
                                                     TODSetupCode = tod.TODSysCode,
                                                     TODSetupDesc = tod.TODLongDesc,
                                                     UOMId = tcomp.UOMId,
                                                     UOMDesc = lkp != null ? lkpuom.Longdescription : null
                                                 }).ToList();

                if (tariffComponentViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        tariffComponentViewModels = _genericMethodUtility.FilterListData(tariffComponentViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    int totPage = tariffComponentViewModels.Count();
                    tariffComponentViewModels = _genericMethodUtility.UsePagingSortingInData(tariffComponentViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);
                    tariffComponentViewModels.ForEach(t => { t.TotalRowNo = totPage; });
                }
                return tariffComponentViewModels;
            }
            else
                return null;
        }

        public TariffComponentViewModel GetTariffComponentById(long tariffComponentId)
        {
            TariffComponentViewModel tariffComponentViewModel = (from tcomp in _dbContext.Tariffcomponents
                                                                 join lg in _dbContext.Ledgers on tcomp.LedgerId equals lg.Ledgerid
                                                                 join lkp in _dbContext.Lookups on tcomp.CategoryTypeId equals lkp.Id into lkpGroup
                                                                 from lkp in lkpGroup.DefaultIfEmpty()
                                                                 join tod in _dbContext.TODSetups on tcomp.TODSetupId equals tod.Id into todGroup
                                                                 from tod in todGroup.DefaultIfEmpty()
                                                                 join lkpuom in _dbContext.Lookups on tcomp.UOMId equals lkpuom.Id into lkpuomGroup
                                                                 from lkpuom in lkpuomGroup.DefaultIfEmpty()
                                                                 where tcomp.IsDeleted == false && tcomp.IsActive == true
                                                                 && tcomp.TariffComponentId == tariffComponentId
                                                                 select new TariffComponentViewModel()
                                                                 {
                                                                     Tariffcomponentid = tcomp.TariffComponentId,
                                                                     Tariffcomponentshortdesc = tcomp.TariffComponentShortDesc,
                                                                     Tariffcomponentlongdesc = tcomp.TariffComponentLongDesc,
                                                                     Tariffcomponentsyscode = tcomp.TariffComponentSysCode,
                                                                     Serviceid = tcomp.ServiceId,
                                                                     SubLedgerId = tcomp.SubLedgerId,
                                                                     IsTODApply = tcomp.IsTODApply,
                                                                     LedgerId = tcomp.LedgerId,
                                                                     LedgerDesc = lg.Ledgershortdesc,
                                                                     CategoryTypeId = tcomp.CategoryTypeId,
                                                                     CategoryTypeDesc = lkp.Longdescription,
                                                                     TODSetupId = tcomp.TODSetupId,
                                                                     TODSetupCode = tod.TODSysCode,
                                                                     TODSetupDesc = tod.TODLongDesc,
                                                                     UOMId = tcomp.UOMId,
                                                                     UOMDesc = lkp != null ? lkpuom.Longdescription : null
                                                                 }).FirstOrDefault();

            return tariffComponentViewModel;
        }

        public async Task<int> CheckTariffComponentCodeExistance(long tariffComponentId, string ComponentCode)
        {
            if (tariffComponentId > 0)
            {
                return await _dbContext.Tariffcomponents.Where(s => s.TariffComponentSysCode == ComponentCode && s.TariffComponentId != tariffComponentId && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
            else
            {
                return await _dbContext.Tariffcomponents.Where(s => s.TariffComponentSysCode == ComponentCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
        }

        public async Task<IList<TariffCategoryTariffComponentViewModel>> GetRecordsByTariffComponnetId(long tariffComponentID)
        {
            List<TariffCategoryTariffComponentViewModel> lstTCTCVM = await (from tcc in _dbContext.Tariffcategorytariffcomponents
                                                                            where tcc.IsActive == true && tcc.IsDeleted == false
                                                                            && tcc.Tariffcomponentid == tariffComponentID
                                                                            orderby tcc.Id
                                                                            select new TariffCategoryTariffComponentViewModel()
                                                                            {
                                                                                Id = tcc.Id,
                                                                                Tariffcategoryid = tcc.Tariffcategoryid,
                                                                                Tariffcomponentid = tcc.Tariffcomponentid,
                                                                                Serviceid = tcc.Serviceid
                                                                            }).ToListAsync();
            return lstTCTCVM;
        }

        public async Task<IList<TariffComponentCategoryRateslabViewModel>> GetRatesLabByComponentID(long compoenntId)
        {
            List<TariffComponentCategoryRateslabViewModel> lstTCCRLVM = await (from tccr in _dbContext.Tariffcomponentcategoryrateslabs
                                                                               where tccr.IsActive == true && tccr.IsDeleted == false
                                                                               && tccr.Tariffcomponentid == compoenntId
                                                                               select new TariffComponentCategoryRateslabViewModel()
                                                                               {
                                                                                   Tariffcomponentcategoryrateslabid = tccr.Tariffcomponentcategoryrateslabid,
                                                                                   Tariffcategoryid = tccr.Tariffcategoryid,
                                                                                   Tariffcomponentid = tccr.Tariffcomponentid,
                                                                                   Rateslabid = tccr.Rateslabid
                                                                               }
                                                                                ).ToListAsync();
            return lstTCCRLVM;
        }

        public async Task<IList<RebateTariffMappingViewModel>> GetRebateTariffMappingByComponentID(long compoenntId)
        {

            List<RebateTariffMappingViewModel> lstRTMappingVM = await (from tccr in _dbContext.RebateTariffMappings
                                                                       where tccr.IsActive == true && tccr.IsDeleted == false
                                                                       && tccr.TariffComponentId == compoenntId
                                                                       select new RebateTariffMappingViewModel()
                                                                       {
                                                                           RebateTariffMappingId = tccr.RebateTariffMappingId,
                                                                           TariffComponentId = tccr.TariffComponentId,
                                                                           RebateId = tccr.RebateId,
                                                                           RebateStartMonthId = tccr.RebateStartMonthId,
                                                                           RebateEndMonthId = tccr.RebateEndMonthId
                                                                       }).ToListAsync();
            return lstRTMappingVM;

        }

        public async Task<Tariffcomponent> GetById(long id)
        {
            return await _dbContext.Tariffcomponents.Where(x => x.TariffComponentId == id && x.IsActive == true && x.IsDeleted == false).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Method for checking the mapping existance of Tariff Component with TOD Setup and UOM while create or update the record
        /// </summary>
        /// <param name="componentId"></param>
        /// <param name="todSetupId"></param>
        /// <param name="uomId"></param>
        /// <returns></returns>
        public async Task<int> CheckTariffComponentTODMapping(long componentId, int todSetupId, int uomId)
        {
            if (componentId > 0)
            {
                return await _dbContext.Tariffcomponents.Where(s => s.TODSetupId == todSetupId && s.UOMId == uomId && s.TariffComponentId != componentId && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
            else
            {
                return await _dbContext.Tariffcomponents.Where(s => s.TODSetupId == todSetupId && s.UOMId == uomId && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }
        }
    }
}

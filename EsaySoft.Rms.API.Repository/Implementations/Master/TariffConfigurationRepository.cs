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
    public class TariffConfigurationRepository : Repository<Tariffcategorytariffcomponent>, ITariffConfigurationRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericMethodUtility;

        public TariffConfigurationRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericUtility;
        }

        #region Old Tariff Configuration
        public async Task<TariffConfigurationOldViewModel> GetTariffConfigurationById(int tariffCategoryId)
        {
            TariffConfigurationOldViewModel tariffConfivm = new TariffConfigurationOldViewModel();

            var _months = _dbContext.FinancialYearDetails.Where(s => s.IsActive == true).ToList();
            var tariffConfig = await (from tcat in _dbContext.Tariffcategories
                                      join st in _dbContext.Supplytypes on tcat.SupplyTypeId equals st.Supplytypeid
                                      join tcom in _dbContext.Tariffcomponentcategoryrateslabs on tcat.TariffCategoryId equals tcom.Tariffcategoryid into tCon
                                      from c in tCon.DefaultIfEmpty()
                                      join pamount in _dbContext.TariffPlanWiseMinPayAmounts on tcat.TariffCategoryId equals pamount.TariffCategoryId into pCon
                                      from p in pCon.DefaultIfEmpty()
                                      where tcat.SupplyTypeId == st.Supplytypeid && tcat.TariffCategoryId == tariffCategoryId
                                      select new TariffConfigurationOldViewModel()
                                      {
                                          Tariffcategoryid = tcat.TariffCategoryId,
                                          Tariffcategoryshortdesc = tcat.TariffCategoryShortDesc ?? "",
                                          Tariffcategorylongdesc = tcat.TariffCategoryLongDesc ?? "",
                                          Supplytypeid = tcat.SupplyTypeId ?? 0,
                                          Isslab = tcat.IsSlab,
                                          IsActive = tcat.IsActive,
                                          Tariffcategorysyscode = tcat.TariffCategorySysCode ?? "",
                                          Startdate = (DateTime)tcat.StartDate!,
                                          Enddate = (DateTime)tcat.EndDate!,
                                          CreatedOn = tcat.CreatedOn,
                                          Createdby = tcat.Createdby,
                                          UpdatedOn = tcat.UpdatedOn,
                                          Updatedby = tcat.Updatedby,
                                          IsDeleted = tcat.IsDeleted,
                                          Supplytypesyscode = st.Supplytypesyscode,
                                          Supplytypeshortdesc = st.Supplytypeshortdesc,
                                          Supplytypelongdesc = st.Supplytypelongdesc,
                                          Powerfactor = tcat.PowerFactor ?? 0,
                                          Loadtype = tcat.LoadType,
                                          Serviceid = tcat.ServiceId,
                                          IsEditable = DateTime.SpecifyKind((DateTime)tcat.StartDate, DateTimeKind.Utc) > DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc) ? true : false,
                                          IsMinimumPaidAmountApplicable = p.TariffPlanWiseMinPayAmountId != null ? true : false,
                                          TariffPlanWiseMinPayAmountId = p.TariffPlanWiseMinPayAmountId,
                                          CalculationType = p.CalculationType,
                                          MinimumAmount = p.Amount
                                      }).FirstOrDefaultAsync();

            tariffConfig.lstRebateTariffPlans = new List<RebateTariffPlanMappingViewModel>();

            if (tariffConfig != null)
            {
                var tariffComponentViewModels = (from tcomp in _dbContext.Tariffcomponents
                                                 join ttcom in _dbContext.Tariffcategorytariffcomponents on tcomp.TariffComponentId equals ttcom.Tariffcomponentid
                                                 join tconf in _dbContext.Tariffcomponentcategoryrateslabs on new { ttcom.Tariffcomponentid, ttcom.Tariffcategoryid } equals new { tconf.Tariffcomponentid, tconf.Tariffcategoryid }
                                                 join payp in _dbContext.Paymentprecedences on new { ttcom.Tariffcategoryid, ttcom.Tariffcomponentid } equals new { payp.Tariffcategoryid, payp.Tariffcomponentid }
                                                 join rslab in _dbContext.Rateslabs on tconf.Rateslabid equals rslab.Rateslabid
                                                 where tcomp.IsDeleted == false && tcomp.IsActive == true && tconf.Tariffcategoryid == tariffCategoryId && ttcom.IsActive == true && ttcom.IsDeleted == false
                                                 && rslab.IsDeleted == false && rslab.IsActive == true && payp.IsDeleted == false && payp.IsActive == true
                                                 orderby payp.Precedenceno
                                                 select new TariffConfigureComponentOldViewModel()
                                                 {
                                                     Id = ttcom.Id,
                                                     TriffcomponentcategoryrateslabId = tconf.Tariffcomponentcategoryrateslabid,
                                                     Tariffcomponentid = tcomp.TariffComponentId,
                                                     Tariffcomponentshortdesc = tcomp.TariffComponentShortDesc,
                                                     Tariffcomponentlongdesc = tcomp.TariffComponentLongDesc,
                                                     Isactive = tcomp.IsActive,
                                                     Tariffcomponentsyscode = tcomp.TariffComponentSysCode,
                                                     PaymentPrecedence = payp.Precedenceno,
                                                     PaymentPrecedenceId = payp.Paymentprecedenceid,
                                                     IsTodApply = tcomp.IsTODApply,
                                                     CategoryTypeId = tcomp.CategoryTypeId,
                                                     RateSlab = new RateSlabViewModel()
                                                     {
                                                         Rateslabid = rslab.Rateslabid,
                                                         Rateslabshortdesc = rslab.Rateslabshortdesc,
                                                         Rateslabtype = rslab.Rateslabtype,
                                                         Istodapply = rslab.Istodapply,
                                                         Uomid = rslab.Uomid,
                                                         Uomdesc = rslab.Uomdesc
                                                     }
                                                 }).ToList();

                if (tariffComponentViewModels != null && tariffComponentViewModels.Any())
                {
                    var _rebates = _dbContext.RebateTariffMappings.Where(x => x.TariffCategoryId == tariffCategoryId && x.IsActive == true && x.IsDeleted == false).ToList();
                    foreach (var item in tariffComponentViewModels)
                    {
                        if (_rebates != null && _rebates.Any())
                        {
                            var _rebate = _rebates.FirstOrDefault(x => x.TariffComponentId == item.Tariffcomponentid);
                            if (_rebate != null)
                            {
                                item.IsRebateApplicable = true;
                                item.RebateTariffMappingId = _rebate.RebateTariffMappingId;
                                item.RebateId = _rebate.RebateId;
                                item.RebateStartMonthId = _rebate.RebateStartMonthId;
                                item.RebateEndMonthId = _rebate.RebateEndMonthId;

                                var _startMonth = _months.FirstOrDefault(x => x.Id == _rebate.RebateStartMonthId);
                                if (_startMonth != null)
                                {
                                    item.RebateStartYearId = _startMonth.Finyearid;
                                }

                                if (_rebate.RebateEndMonthId != null)
                                {
                                    var _endMonth = _months.FirstOrDefault(x => x.Id == _rebate.RebateEndMonthId);
                                    if (_endMonth != null)
                                    {
                                        item.RebateEndYearId = _endMonth.Finyearid;
                                    }
                                }
                            }
                        }
                    }
                }

                if (tariffComponentViewModels != null)
                {
                    tariffConfig.lstTariffConfigComponents = new List<TariffConfigureComponentOldViewModel>();
                    tariffConfig.lstTariffConfigComponents = tariffComponentViewModels;
                    long compId = 0;
                    int rtslabid = 0;
                    for (int i = 0; i < tariffConfig.lstTariffConfigComponents.Count; i++)
                    {
                        if (tariffConfig.lstTariffConfigComponents[i].RateSlab.Rateslabid > 0)
                        {
                            compId = tariffConfig.lstTariffConfigComponents[i].Tariffcomponentid;
                            rtslabid = tariffConfig.lstTariffConfigComponents[i].RateSlab.Rateslabid;
                            var rateslabdetail = (from rsd in _dbContext.Rateslabdetails
                                                  where rsd.RateSlabId == rtslabid && rsd.ComponentId == compId && rsd.IsActive == true && rsd.IsDeleted == false
                                                  orderby rsd.Id
                                                  select new RateSlabDetailViewModel()
                                                  {
                                                      Rateslabdetailid = rsd.Id,
                                                      Maxunit = rsd.MaxUnit,
                                                      Minunit = rsd.MinUnit,
                                                      Unitprice = rsd.UnitPrice,
                                                      Unitpercentage = rsd.UnitPercentage,
                                                      Validationapply = rsd.ValidationApplied,
                                                      Validationrule = rsd.ValidationRule ?? "",
                                                      Validationvalue = rsd.ValidationValue,
                                                      PercentComponentId = rsd.PercentComponentid,
                                                      CalculationBasis = rsd.CalculationBasis
                                                  }).ToList();
                            if (rateslabdetail != null)
                            {
                                tariffConfig.lstTariffConfigComponents[i].RateSlab.RateSlabDetailViewModels = new List<RateSlabDetailViewModel>();

                                tariffConfig.lstTariffConfigComponents[i].RateSlab.RateSlabDetailViewModels = rateslabdetail;

                            }
                        }
                    }

                }

                if (tariffCategoryId > 0)
                {
                    var _tariffPlanRebatLists = _dbContext.RebateTariffPlanMappings.Where(x => x.TariffCategoryId == tariffCategoryId).ToList();
                    if (_tariffPlanRebatLists != null && _tariffPlanRebatLists.Any())
                    {
                        List<RebateTariffPlanMappingViewModel> tariffPlanMappingViewModels = new List<RebateTariffPlanMappingViewModel>();
                        foreach (var item in _tariffPlanRebatLists)
                        {
                            var _tariffPlanRebate = new RebateTariffPlanMappingViewModel()
                            {
                                IsRebateApplicable = true,
                                RebateTariffPlanMappingId = item.RebateTariffPlanMappingId,
                                TariffCategoryId = item.TariffCategoryId,
                                RebateId = item.RebateId,
                                RebateStartMonthId = item.RebateStartMonthId,
                                RebateEndMonthId = item.RebateEndMonthId
                            };

                            var _startMonth = _months.FirstOrDefault(x => x.Id == item.RebateStartMonthId);
                            if (_startMonth != null)
                            {
                                _tariffPlanRebate.RebateStartYearId = _startMonth.Finyearid;
                            }

                            if (_tariffPlanRebate.RebateEndMonthId != null)
                            {
                                var _endMonth = _months.FirstOrDefault(x => x.Id == _tariffPlanRebate.RebateEndMonthId);
                                if (_endMonth != null)
                                {
                                    _tariffPlanRebate.RebateEndYearId = _endMonth.Finyearid;
                                }
                            }
                            tariffPlanMappingViewModels.Add(_tariffPlanRebate);
                        }
                        tariffConfig.lstRebateTariffPlans = tariffPlanMappingViewModels;
                    }
                }
            }

            tariffConfivm = tariffConfig;
            return tariffConfivm;
        }

        #endregion

        /// <summary>
        /// Method for get all tariff configurations with pagination and filtering
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<TariffConfigurationListViewModel>, int totalCount)> GetAllTariffConfigurations(BaseSearchShortParams searchParams)
        {
            var _data = await (from tc in _dbContext.Tariffcategories
                               join st in _dbContext.Supplytypes on tc.SupplyTypeId equals st.Supplytypeid
                               where tc.SupplyTypeId == st.Supplytypeid && tc.IsDeleted == false && tc.IsActive == true
                               select new TariffConfigurationListViewModel()
                               {
                                   TariffCategoryId = tc.TariffCategoryId,
                                   TariffSysCode = tc.TariffCategorySysCode ?? "",
                                   TariffName = tc.TariffCategoryShortDesc ?? "",
                                   TariffDescription = tc.TariffCategoryLongDesc ?? "",
                                   SupplyTypeId = tc.SupplyTypeId ?? 0,
                                   SupplyName = st.Supplytypeshortdesc,
                                   FromDate = tc.StartDate != null ? tc.StartDate.Value.Date : null,
                                   EndDate = tc.EndDate != null ? tc.EndDate.Value.Date : null,
                                   ComponentCount = _dbContext.Tariffcategorytariffcomponents
                                       .Where(x => x.Tariffcategoryid == tc.TariffCategoryId && x.IsActive == true && x.IsDeleted == false)
                                       .Count()
                               }).ToListAsync();
            if (_data.Count > 0)
            {
                if (!string.IsNullOrEmpty(searchParams.SearchColumn))
                {
                    _data = _genericMethodUtility.FilterListData(_data, searchParams.SearchColumn, searchParams.SearchText.ToLower(), searchParams.SearchDataType);
                }
            }
            int total = _data.Count();

            _data = _genericMethodUtility.UsePagingSortingInData(_data, searchParams.PageNo, searchParams.PageSize, searchParams.OrderByColumn, searchParams.OrderBy);
            var result = _data.ToList();

            return (result, total);
        }

        /// <summary>
        /// Method for getting tariff category component list by category id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<List<TariffConfigurationComponentViewModel>> GetTariffCategoryComponentList(int tariffCategoryId)
        {
            var _data = await (from ttcom in _dbContext.Tariffcategorytariffcomponents
                               join tcom in _dbContext.Tariffcomponents on ttcom.Tariffcomponentid equals tcom.TariffComponentId
                               join tr in _dbContext.Tariffcomponentcategoryrateslabs on ttcom.Id equals tr.TariffCategoryTariffComponentId
                               join rs in _dbContext.Rateslabs on tr.Rateslabid equals rs.Rateslabid
                               join pp in _dbContext.Paymentprecedences on ttcom.Id equals pp.TariffCategoryTariffComponentId
                               where ttcom.Tariffcategoryid == tariffCategoryId && tcom.IsActive == true && tcom.IsDeleted == false
                               orderby pp.Precedenceno, ttcom.Id
                               select new TariffConfigurationComponentViewModel()
                               {
                                   Id = ttcom.Id,
                                   TariffComponentId = ttcom.Tariffcomponentid,
                                   TariffComponentCode = tcom.TariffComponentSysCode,
                                   TariffComponentLongDesc = tcom.TariffComponentLongDesc,
                                   TariffComponentShortDesc = tcom.TariffComponentShortDesc,
                                   ComponentTypeId = tcom.CategoryTypeId,
                                   CalculationSequence = pp.Precedenceno,
                                   RateSlabCode = rs.Rateslabsyscode,
                                   RateSlabDescption = rs.Rateslabshortdesc,
                                   IsTODApply = tcom.IsTODApply
                               }).ToListAsync();
            return _data;
        }

        /// <summary>
        /// Method for getting pending tariff components which are not added in tariff category against category id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<List<TariffConfigurationComponentViewModel>> GetPendingTariffComponentList(int tariffCategoryId)
        {
            var _data = await (from tcom in _dbContext.Tariffcomponents
                               where tcom.IsActive == true && tcom.IsDeleted == false
                               && !_dbContext.Tariffcategorytariffcomponents.Any(x => x.Tariffcomponentid == tcom.TariffComponentId && x.Tariffcategoryid == tariffCategoryId && x.IsActive == true && x.IsDeleted == false)
                               select new TariffConfigurationComponentViewModel()
                               {
                                   TariffComponentId = tcom.TariffComponentId,
                                   TariffComponentShortDesc = tcom.TariffComponentShortDesc,
                                   TariffComponentLongDesc = tcom.TariffComponentLongDesc,
                                   TariffComponentCode = tcom.TariffComponentSysCode,
                                   ComponentTypeId = tcom.CategoryTypeId,
                                   IsTODApply = tcom.IsTODApply
                               }).ToListAsync();
            return _data;
        }

        /// <summary>
        /// Method for getting tariff configuration details by tariff category tariff component id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<TariffConfigurationViewModel> GetTariffConfigurationInfoById(long id)
        {
            var _data = await (from ttcom in _dbContext.Tariffcategorytariffcomponents
                               join tcat in _dbContext.Tariffcategories on ttcom.Tariffcategoryid equals tcat.TariffCategoryId
                               join tcom in _dbContext.Tariffcomponents on ttcom.Tariffcomponentid equals tcom.TariffComponentId
                               join tcr in _dbContext.Tariffcomponentcategoryrateslabs on ttcom.Id equals tcr.TariffCategoryTariffComponentId
                               join rs in _dbContext.Rateslabs on tcr.Rateslabid equals rs.Rateslabid
                               join pp in _dbContext.Paymentprecedences on ttcom.Id equals pp.TariffCategoryTariffComponentId
                               where ttcom.Id == id && ttcom.IsActive == true && ttcom.IsDeleted == false
                               select new TariffConfigurationViewModel()
                               {
                                   Id = ttcom.Id,
                                   TariffCategoryId = ttcom.Tariffcategoryid,
                                   TariffCategoryDesc = tcat.TariffCategoryLongDesc,
                                   TariffComponentId = ttcom.Tariffcomponentid,
                                   TariffComponentDesc = tcom.TariffComponentLongDesc,
                                   TariffComponentCode = tcom.TariffComponentSysCode,
                                   IsRebateApplicable = ttcom.IsRebateApplicable,
                                   TariffComponentCategoryRateSlabId = tcr.Tariffcomponentcategoryrateslabid,
                                   RateSlabId = tcr.Rateslabid,
                                   RateSlabDesc = rs.Rateslablongdesc,
                                   RateSlabType = rs.Rateslabtype,
                                   PaymentPrecedenceId = pp.Paymentprecedenceid,
                                   PrecedenceNo = pp.Precedenceno,
                                   MinAmountCalculationTypeId = 0,
                                   MinimumAmount = 0,
                                   ComponentTypeId = tcom.CategoryTypeId,
                               }).FirstOrDefaultAsync();

            if (_data != null)
            {
                // Populate MinAmountCalculationTypeId and MinimumAmount from TariffPlanWiseMinPayAmounts
                var minPayAmount = await _dbContext.TariffPlanWiseMinPayAmounts
                    .Where(x => x.TariffCategoryId == _data.TariffCategoryId && x.IsActive == true && x.IsDeleted == false)
                    .FirstOrDefaultAsync();

                if (minPayAmount != null)
                {
                    _data.MinAmountCalculationTypeId = minPayAmount.CalculationType;
                    _data.MinimumAmount = minPayAmount.Amount;
                }

                // Populate SlabData
                var slabDataList = await (from rsd in _dbContext.Rateslabdetails
                                          join tcrs in _dbContext.Tariffcomponentcategoryrateslabs on rsd.TariffComponentCategoryRateSlabId equals tcrs.Tariffcomponentcategoryrateslabid
                                          where tcrs.TariffCategoryTariffComponentId == _data.Id
                                                && rsd.IsActive == true
                                                && rsd.IsDeleted == false
                                          orderby rsd.Id
                                          select new
                                          {
                                              TariffComponentCategoryRateSlabId = tcrs.Tariffcomponentcategoryrateslabid,
                                              StartDate = rsd.StartDate,
                                              EndDate = rsd.EndDate,
                                              ComponentId = rsd.ComponentId,
                                              PercentComponentid = rsd.PercentComponentid,
                                              ValidationApplied = rsd.ValidationApplied,
                                              ValidationRule = rsd.ValidationRule,
                                              ValidationValue = rsd.ValidationValue,
                                              CalculationBasis = rsd.CalculationBasis,
                                              RateSlabId = rsd.RateSlabId
                                          }).ToListAsync();

                _data.SlabData = slabDataList
                    .GroupBy(x => new { x.TariffComponentCategoryRateSlabId, x.StartDate, x.EndDate })
                    .Select(g => g.First())
                    .Select(item => new TariffRateSlabViewModel
                    {
                        TariffComponentCategoryRateSlabId = item.TariffComponentCategoryRateSlabId,
                        StartDate = item.StartDate,
                        EndDate = item.EndDate,
                        ComponentId = item.ComponentId,
                        PercentComponentid = item.PercentComponentid,
                        ValidationApplied = item.ValidationApplied,
                        ValidationRule = item.ValidationRule,
                        ValidationValue = item.ValidationValue,
                        CalculationBasis = item.CalculationBasis,
                        RateSlabId = item.RateSlabId,
                        RateSlabDetail = new List<TariffRateSlabDetailViewModel>()
                    }).ToList();

                // Populate RateSlabDetail for each unique slab
                foreach (var slab in _data.SlabData)
                {
                    slab.RateSlabDetail = await _dbContext.Rateslabdetails
                        .Where(x => x.TariffComponentCategoryRateSlabId == slab.TariffComponentCategoryRateSlabId && x.IsActive == true && x.IsDeleted == false
                                    && x.StartDate.Date == slab.StartDate.Date && x.EndDate.Date == slab.EndDate.Date)
                        .Select(rd => new TariffRateSlabDetailViewModel
                        {
                            Id = rd.Id,
                            MinUnit = rd.MinUnit,
                            MaxUnit = rd.MaxUnit,
                            UnitPrice = rd.UnitPercentage > 0 ? rd.UnitPercentage : rd.UnitPrice,
                            UnitPercentage = rd.UnitPercentage,
                            UOMTypeId = rd.UOMTypeId
                        }).ToListAsync();
                }

                // Populate TariffRebateData (Tariff Plan wise rebates)
                _data.TariffRebateData = await (from rtpm in _dbContext.RebateTariffPlanMappings
                                                join fm in _dbContext.FinancialYearDetails on rtpm.RebateStartMonthId equals fm.Id
                                                join fm1 in _dbContext.FinancialYearDetails on rtpm.RebateEndMonthId equals fm1.Id
                                                join fmy in _dbContext.FinancialYears on fm.Finyearid equals fmy.Id into fmyCon
                                                from fmy in fmyCon.DefaultIfEmpty()
                                                join fm1y in _dbContext.FinancialYears on fm1.Finyearid equals fm1y.Id into fm1yCon
                                                from fm1y in fm1yCon.DefaultIfEmpty()
                                                where rtpm.TariffCategoryId == _data.TariffCategoryId
                                                      && rtpm.IsActive == true
                                                      && rtpm.IsDeleted == false
                                                select new TariffWiseRebateViewModel
                                                {
                                                    RebateTariffPlanMappingId = rtpm.RebateTariffPlanMappingId,
                                                    RebateId = rtpm.RebateId,
                                                    TariffCategoryId = (int)rtpm.TariffCategoryId,
                                                    RebateStartMonthId = rtpm.RebateStartMonthId,
                                                    RebateEndMonthId = rtpm.RebateEndMonthId,
                                                    StartMonthYearId = fm.Finyearid,
                                                    EndMonthYearId = fm1.Finyearid
                                                }).ToListAsync();

                // Populate TariffComponentRebateData (Component wise rebates)
                _data.TariffComponentRebateData = await (from rtm in _dbContext.RebateTariffMappings
                                                         join fm in _dbContext.FinancialYearDetails on rtm.RebateStartMonthId equals fm.Id
                                                         join fm1 in _dbContext.FinancialYearDetails on rtm.RebateEndMonthId equals fm1.Id
                                                         join fmy in _dbContext.FinancialYears on fm.Finyearid equals fmy.Id into fmyCon
                                                         from fmy in fmyCon.DefaultIfEmpty()
                                                         join fm1y in _dbContext.FinancialYears on fm1.Finyearid equals fm1y.Id into fm1yCon
                                                         from fm1y in fm1yCon.DefaultIfEmpty()
                                                         where rtm.TariffCategoryId == _data.TariffCategoryId
                                                               && rtm.TariffComponentId == _data.TariffComponentId
                                                               && rtm.IsActive == true
                                                               && rtm.IsDeleted == false
                                                         select new TariffComponentWiseRebateViewModel
                                                         {
                                                             RebateTariffMappingId = rtm.RebateTariffMappingId,
                                                             TariffCategoryTariffComponentId = rtm.TariffCategoryTariffComponentId,
                                                             RebateId = rtm.RebateId,
                                                             RebateStartMonthId = rtm.RebateStartMonthId,
                                                             RebateEndMonthId = rtm.RebateEndMonthId,
                                                             StartMonthYearId = fm.Finyearid,
                                                             EndMonthYearId = fm1.Finyearid
                                                         }).ToListAsync();
            }

            return _data;
        }
    }
}
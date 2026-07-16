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
    public class TariffCategoryRepository : Repository<Tariffcategory>, ITariffCategoryRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericUtility;

        public TariffCategoryRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericUtility = genericUtility;
        }

        /// <summary>
        /// Method for getting all tariff categories
        /// </summary>
        /// <param name="paramsObj"></param>
        /// <returns></returns>
        public async Task<IList<TariffCategoryViewModel>> GetAllTariffCategory(BaseSearchShortParams paramsObj)
        {
            int iPageNo = 0;
            int iPagesize = 0;
            int totalnoRowCnt = 0;
            if (paramsObj != null)
            {
                iPageNo = paramsObj.PageNo;
                iPagesize = paramsObj.PageSize;

                var tariffCategoryViewModels = await (from tcat in _dbContext.Tariffcategories
                                                      join st in _dbContext.Supplytypes on tcat.SupplyTypeId equals st.Supplytypeid
                                                      join lkup in _dbContext.Lookups on tcat.PrepaidPostpaidType equals lkup.Id
                                                      join cat in _dbContext.Lookups on tcat.CategoryId equals cat.Id into catGroup
                                                      from cat in catGroup.DefaultIfEmpty()
                                                      join lkd in _dbContext.Lookups on tcat.DueDateBasis equals lkd.Id into lkdDueDay
                                                      from lkd in lkdDueDay.DefaultIfEmpty()
                                                      where tcat.SupplyTypeId == st.Supplytypeid && tcat.IsActive == true && tcat.IsDeleted == false
                                                      orderby tcat.TariffCategoryId descending
                                                      select new TariffCategoryViewModel()
                                                      {
                                                          Tariffcategoryid = tcat.TariffCategoryId,
                                                          Tariffcategoryshortdesc = tcat.TariffCategoryShortDesc,
                                                          Tariffcategorylongdesc = tcat.TariffCategoryLongDesc,
                                                          Supplytypeid = tcat.SupplyTypeId,
                                                          Isslab = tcat.IsSlab,
                                                          IsActive = tcat.IsActive,
                                                          Tariffcategorysyscode = tcat.TariffCategorySysCode,
                                                          Startdate = (DateTime)tcat.StartDate,
                                                          Enddate = (DateTime)tcat.EndDate,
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
                                                          LedgerId = tcat.LedgerId,
                                                          LedgerDesc = "",
                                                          PrepaidPostpaidType = tcat.PrepaidPostpaidType,
                                                          PrepaidPostpaidDesc = lkup.Longdescription,
                                                          Noofdays = tcat.Noofdays,
                                                          CreatedbyName = tcat.Createdby,
                                                          UpdatedbyName = tcat.Updatedby,
                                                          CategoryId = tcat.CategoryId,
                                                          CategoryDesc = cat.Longdescription,
                                                          DueDayBasis = tcat.DueDateBasis,
                                                          DueDayBasisDesc = lkd.Longdescription,
                                                          DueDay = tcat.DueDay
                                                      }).ToListAsync();

                if (tariffCategoryViewModels != null && tariffCategoryViewModels.Count > 0)
                {
                    if (!string.IsNullOrEmpty(paramsObj.SearchColumn))
                    {
                        tariffCategoryViewModels = _genericUtility.FilterListData(tariffCategoryViewModels, paramsObj.SearchColumn, paramsObj.SearchText.ToLower(), paramsObj.SearchDataType);
                    }
                    totalnoRowCnt = tariffCategoryViewModels.Count;
                    tariffCategoryViewModels = _genericUtility.UsePagingSortingInData(tariffCategoryViewModels, iPageNo, iPagesize, paramsObj.OrderByColumn, paramsObj.OrderBy);

                    tariffCategoryViewModels.ForEach(o => { o.TotalRowNo = totalnoRowCnt; });
                }
                return tariffCategoryViewModels;
            }
            else
                return null;
        }

        /// <summary>
        /// Method for getting tariff category by id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public TariffCategoryViewModel GetTariffCategoryById(int tariffCategoryId)
        {
            var tariffCategoryViewModels = (from tcat in _dbContext.Tariffcategories
                                            join st in _dbContext.Supplytypes on tcat.SupplyTypeId equals st.Supplytypeid
                                            join cat in _dbContext.Lookups on tcat.CategoryId equals cat.Id into catGroup
                                            from cat in catGroup.DefaultIfEmpty()
                                            join lkd in _dbContext.Lookups on tcat.DueDateBasis equals lkd.Id into lkdDueDay
                                            from lkd in lkdDueDay.DefaultIfEmpty()
                                            where tcat.TariffCategoryId == tariffCategoryId
                                            select new TariffCategoryViewModel()
                                            {
                                                Tariffcategoryid = tcat.TariffCategoryId,
                                                Tariffcategoryshortdesc = tcat.TariffCategoryShortDesc,
                                                Tariffcategorylongdesc = tcat.TariffCategoryLongDesc,
                                                Supplytypeid = tcat.SupplyTypeId,
                                                Isslab = tcat.IsSlab,
                                                IsActive = tcat.IsActive,
                                                Tariffcategorysyscode = tcat.TariffCategorySysCode,
                                                Startdate = (DateTime)tcat.StartDate,
                                                Enddate = (DateTime)tcat.EndDate,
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
                                                LedgerId = tcat.LedgerId,
                                                LedgerDesc = "",
                                                PrepaidPostpaidType = tcat.PrepaidPostpaidType,
                                                Noofdays = tcat.Noofdays,
                                                CategoryId = tcat.CategoryId,
                                                CategoryDesc = cat.Longdescription,
                                                DueDayBasis = tcat.DueDateBasis,
                                                DueDayBasisDesc = lkd.Longdescription,
                                                DueDay = tcat.DueDay
                                            }).FirstOrDefault();

            return tariffCategoryViewModels;
        }

        /// <summary>
        /// Method for getting tariff category id by description
        /// </summary>
        /// <param name="tariffCategoryCode"></param>
        /// <returns></returns>
        public async Task<int?> GetTariffCategoryIdByDescription(string tariffCategoryCode)
        {
            tariffCategoryCode = tariffCategoryCode.Trim().ToLower();
            return await _dbContext.Tariffcategories
                .Where(a => a.TariffCategorySysCode != null && a.TariffCategorySysCode.ToLower() == tariffCategoryCode)
                .Select(a => a.TariffCategoryId)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Method for checking tariff category code existance
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <param name="CategoryCode"></param>
        /// <returns></returns>
        public async Task<int> CheckTariffCategoryCodeExistance(int tariffCategoryId, string CategoryCode)
        {
            if (tariffCategoryId > 0)
            {
                return await _dbContext.Tariffcategories.Where(s => s.TariffCategorySysCode == CategoryCode && s.TariffCategoryId != tariffCategoryId && s.IsActive == true && s.IsDeleted == false).CountAsync();

            }
            else
            {
                return await _dbContext.Tariffcategories.Where(s => s.TariffCategorySysCode == CategoryCode && s.IsActive == true && s.IsDeleted == false).CountAsync();
            }

        }

        /// <summary>
        /// Method for getting tariff category tariff components by tariff category id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<IList<TariffCategoryTariffComponentViewModel>> GetRecordsByTariffCategoryId(int tariffCategoryId)
        {
            List<TariffCategoryTariffComponentViewModel> lstTCTCVM = await (from tcc in _dbContext.Tariffcategorytariffcomponents
                                                                            where tcc.IsActive == true && tcc.IsDeleted == false
                                                                            && tcc.Tariffcategoryid == tariffCategoryId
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

        /// <summary>
        /// Method for getting tariff category rates lab by tariff category id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<IList<TariffComponentCategoryRateslabViewModel>> GetRatesLabByCategoryID(int tariffCategoryId)
        {
            List<TariffComponentCategoryRateslabViewModel> lstTCCRLVM = new List<TariffComponentCategoryRateslabViewModel>();

            lstTCCRLVM = await (from tccr in _dbContext.Tariffcomponentcategoryrateslabs
                                where tccr.IsActive == true && tccr.IsDeleted == false
                                && tccr.Tariffcategoryid == tariffCategoryId
                                select new TariffComponentCategoryRateslabViewModel()
                                {
                                    Tariffcomponentcategoryrateslabid = tccr.Tariffcomponentcategoryrateslabid,
                                    Tariffcategoryid = tccr.Tariffcategoryid,
                                    Tariffcomponentid = tccr.Tariffcomponentid,
                                    Rateslabid = tccr.Rateslabid
                                }).ToListAsync();
            return lstTCCRLVM;
        }

        /// <summary>
        /// Method for getting all tariff categories
        /// </summary>
        /// <returns></returns>
        public async Task<IList<TariffCategoryViewModel>> GetAllTariffCategories()
        {
            var _data = await (from tcat in _dbContext.Tariffcategories
                               join lkup in _dbContext.Lookups on tcat.PrepaidPostpaidType equals lkup.Id
                               join cat in _dbContext.Lookups on tcat.CategoryId equals cat.Id into catGroup
                               from cat in catGroup.DefaultIfEmpty()
                               where tcat.IsActive == true && tcat.IsDeleted == false
                               orderby tcat.TariffCategoryId ascending
                               select new TariffCategoryViewModel()
                               {
                                   Tariffcategoryid = tcat.TariffCategoryId,
                                   Tariffcategoryshortdesc = tcat.TariffCategoryShortDesc,
                                   Tariffcategorylongdesc = tcat.TariffCategoryLongDesc,
                                   Supplytypeid = tcat.SupplyTypeId,
                                   Isslab = tcat.IsSlab,
                                   IsActive = tcat.IsActive,
                                   Tariffcategorysyscode = tcat.TariffCategorySysCode,
                                   Startdate = (DateTime)tcat.StartDate,
                                   Enddate = (DateTime)tcat.EndDate,
                                   IsDeleted = tcat.IsDeleted,
                                   Powerfactor = tcat.PowerFactor ?? 0,
                                   Loadtype = tcat.LoadType,
                                   Serviceid = tcat.ServiceId,
                                   LedgerId = tcat.LedgerId,
                                   PrepaidPostpaidType = tcat.PrepaidPostpaidType,
                                   PrepaidPostpaidDesc = lkup.Longdescription,
                                   Noofdays = tcat.Noofdays,
                                   CategoryId = tcat.CategoryId,
                                   CategoryDesc = cat.Longdescription
                               }).ToListAsync();

            return _data;
        }

        /// <summary>
        /// Method for getting tariff category by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Tariffcategory?> GetByIdAsync(int id)
        {
            return await _dbContext.Tariffcategories.Where(t => t.TariffCategoryId == id).FirstOrDefaultAsync();
        }
    }
}

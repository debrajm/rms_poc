using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Vml;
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
    public class SecurityDepositRepository : Repository<SecurityDeposit>, ISecurityDepositRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public SecurityDepositRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method for Return Security Deposit by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SecurityDeposit> GetById(int id)
        {
            return await _dbContext.SecurityDeposits.FirstOrDefaultAsync(sd => sd.Id == id);
        }

        /// <summary>
        /// Method for Return Security Deposit by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SecurityDepositViewModel> GetSecurityDepositById(int id)
        {
            var _data = await (from sd in _dbContext.SecurityDeposits
                               join tc in _dbContext.Tariffcategories on sd.TariffId equals tc.TariffCategoryId
                               join st in _dbContext.Supplytypes on sd.SupplyTypeId equals st.Supplytypeid
                               join lk in _dbContext.Lookups on sd.AmountTypeId equals lk.Id
                               where sd.Id == id
                               select new SecurityDepositViewModel
                               {
                                   Id = sd.Id,
                                   TariffId = sd.TariffId,
                                   SupplyTypeId = sd.SupplyTypeId,
                                   TariffName = tc.TariffCategoryLongDesc,
                                   SupplyTypeName = st.Supplytypelongdesc,
                                   FromDate = sd.FromDate,
                                   ToDate = sd.ToDate,
                                   FromLoad = sd.FromLoad,
                                   ToLoad = sd.ToLoad,
                                   AmountTypeId = sd.AmountTypeId,
                                   AmountTypeName = lk.Longdescription,
                                   MonthCount = sd.MonthCount,
                                   LoadFactorRate = sd.LoadFactorRate,
                                   FixedAmount = sd.FixedAmount,
                                   MaxSecurityAmount = sd.MaxSecurityAmount,
                                   Expression = sd.Expression,
                                   CreatedOn = sd.CreatedOn,
                                   CreatedBy = sd.Createdby,
                               }).FirstOrDefaultAsync();
            return _data;
        }

        /// <summary>
        /// Method for Return Sercurity Deposit Lists
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<SecurityDepositViewModel>, int)> GetSecurityDeposits(BaseSearchShortParams searchParams)
        {
            var _data = await (from sd in _dbContext.SecurityDeposits
                               join tc in _dbContext.Tariffcategories on sd.TariffId equals tc.TariffCategoryId
                               join st in _dbContext.Supplytypes on sd.SupplyTypeId equals st.Supplytypeid
                               join lk in _dbContext.Lookups on sd.AmountTypeId equals lk.Id
                               where sd.IsActive == true
                               select new SecurityDepositViewModel
                               {
                                   Id = sd.Id,
                                   TariffId = sd.TariffId,
                                   SupplyTypeId = sd.SupplyTypeId,
                                   TariffName = tc.TariffCategoryLongDesc,
                                   SupplyTypeName = st.Supplytypelongdesc,
                                   FromDate = sd.FromDate,
                                   ToDate = sd.ToDate,
                                   FromLoad = sd.FromLoad,
                                   ToLoad = sd.ToLoad,
                                   AmountTypeId = sd.AmountTypeId,
                                   AmountTypeName = lk.Longdescription,
                                   MonthCount = sd.MonthCount,
                                   LoadFactorRate = sd.LoadFactorRate,
                                   FixedAmount = sd.FixedAmount,
                                   MaxSecurityAmount = sd.MaxSecurityAmount,
                                   Expression = sd.Expression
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
        /// Check if there is any overlapping date range for the given tariff and supply type
        /// </summary>
        /// <param name="tariffId"></param>
        /// <param name="supplyTypeId"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="excludeId"></param>
        /// <returns></returns>
        public async Task<bool> HasOverlappingDateRange(int tariffId, int supplyTypeId, DateTime fromDate, DateTime? toDate, int? excludeId = null)
        {
            var query = _dbContext.SecurityDeposits
                .Where(sd => sd.IsActive == true &&
                             sd.IsDeleted == false &&
                             sd.TariffId == tariffId &&
                             sd.SupplyTypeId == supplyTypeId);

            // Exclude current record when updating
            if (excludeId.HasValue && excludeId.Value > 0)
            {
                query = query.Where(sd => sd.Id != excludeId.Value);
            }

            // Check for overlapping date ranges
            // Case 1: New range has no end date (open-ended) - check if it overlaps with any existing range
            if (!toDate.HasValue)
            {
                query = query.Where(sd => !sd.ToDate.HasValue || sd.ToDate.Value >= fromDate);
            }
            else
            {
                // Case 2: New range has an end date - check for any overlap
                query = query.Where(sd => sd.FromDate <= toDate.Value && (!sd.ToDate.HasValue || sd.ToDate.Value >= fromDate));
            }

            return await query.AnyAsync();
        }
    }
}

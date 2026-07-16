using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class LookupRepository : Repository<Lookup>, ILookupRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public LookupRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// method to get lookup by category
        /// </summary>
        /// <param name="lookupCategory"></param>
        /// <param name="utilityType"></param>
        /// <returns></returns>
        public async Task<List<LookupViewModel>> GetByLookupCategory(string lookupCategory, string utilityType)
        {
            List<LookupViewModel> lookups = await _dbContext.Lookups.Where(x => x.Lookupcategory == lookupCategory && x.Isdelete == false
                                                               && (
                                                                    (!string.IsNullOrEmpty(utilityType) && x.UtilityType != null && x.UtilityType.ToUpper() == utilityType.ToUpper())
                                                                    || (string.IsNullOrEmpty(utilityType) && string.IsNullOrEmpty(x.UtilityType))
                                                                ))
                                                     .OrderBy(x => x.Sortorder).AsNoTracking().Select(s => new LookupViewModel
                                                     {
                                                         Id = s.Id,
                                                         Syscode = s.Syscode,
                                                         Shortdescription = s.Shortdescription,
                                                         Longdescription = s.Longdescription,
                                                         Lookupcategory = s.Lookupcategory,
                                                         Lookupvalue = s.Lookupvalue,
                                                         Sortorder = s.Sortorder,
                                                         Parentid = s.Parentid,
                                                         Isdelete = s.Isdelete,
                                                         LocaleCode = string.Join("_", s.Lookupcategory, s.Syscode)
                                                     }).ToListAsync();

            return lookups;
        }

        /// <summary>
        /// method to get lookup category for gas
        /// </summary>
        /// <param name="lookupCategory"></param>
        /// <param name="utilityType"></param>
        /// <returns></returns>
        public async Task<List<Lookup>> GetLookupCategoryList(string lookupCategory, string utilityType)
        {
            string[] arrLookup = lookupCategory.Split(',').ToArray();

            var todLookups = (from l in _dbContext.Lookups
                              where arrLookup.Contains(l.Lookupcategory) && l.IsActive && !l.IsDeleted
                              orderby l.Id, l.Sortorder
                              select new Lookup
                              {
                                  Id = l.Id,
                                  Syscode = l.Syscode,
                                  Shortdescription = l.Shortdescription,
                                  Longdescription = l.Longdescription,
                                  Lookupcategory = l.Lookupcategory,
                                  Sortorder = l.Sortorder
                              }).ToList();

            return todLookups;
        }

        /// <summary>
        /// method to get lookup by category v2
        /// </summary>
        /// <param name="LookupCategory"></param>
        /// <param name="utilityType"></param>
        /// <returns></returns>
        public async Task<IList<LookupViewModelV2>> GetLookupbyLookupCategory(string LookupCategory, string utilityType)
        {
            LookupCategory = LookupCategory ?? string.Empty;
            return await (from lk in _dbContext.Lookups
                          join lk1 in _dbContext.Lookups on lk.Parentid equals lk1.Id
                          where lk.Lookupcategory != null && lk.Lookupcategory.ToUpper() == LookupCategory.ToUpper()
                                        && lk1.IsActive && !lk1.IsDeleted && (
                                                                    (!string.IsNullOrEmpty(utilityType) && lk.UtilityType != null && lk.UtilityType.ToUpper() == utilityType.ToUpper())
                                                                    || (string.IsNullOrEmpty(utilityType) && string.IsNullOrEmpty(lk.UtilityType))
                                                                )
                          select new LookupViewModelV2
                          {
                              Id = lk.Id,
                              Syscode = lk.Syscode,
                              Shortdescription = lk.Shortdescription,
                              Parentid = lk.Parentid,
                              ParentSysCode = lk1.Syscode

                          }).ToListAsync();
        }

        /// <summary>
        /// method to get lookup by syscode
        /// </summary>
        /// <param name="syscode"></param>
        /// <returns></returns>
        public async Task<Lookup> GetLookupBySyscode(string syscode)
        {
            var result = await _dbContext.Lookups.FirstOrDefaultAsync(s => s.Syscode != null && s.Syscode.ToUpper() == syscode.ToUpper());
            return result!;

        }
    }
}

using DocumentFormat.OpenXml.InkML;
using EsaySoft.Rms.API.DataAccessLayer.Arguments;
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.NCMS;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class StreetRepository : Repository<Street>, IStreetRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        protected readonly IGeneticDataProcessService _genericMethodUtility;

        public StreetRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        public async Task<Street?> GetById(int id)
        {
            return await _dbContext.Streets.FindAsync(id);
        }

        public async Task<List<Street>> GetAllStreets()
        {
            return await _dbContext.Streets.Where(s => s.IsActive && !s.IsDeleted).ToListAsync();
        }

        public async Task<(List<LocationViewModel> list, int total)> GetLocations(BaseSearchShortParams searchParam)
        {
            var query = (from str in _dbContext.Streets
                         join ci in _dbContext.Citys on str.CityId equals ci.CityId
                         join s in _dbContext.States on ci.StateId equals s.StateId
                         join co in _dbContext.Countrys on s.CountyId equals co.CountryId
                         select new LocationViewModel
                         {
                             StreetId = str.StreetId,
                             StreetName = str.StreetName,
                             StreetCode = str.StreetCode,
                             CityId = ci.CityId,
                             CityName = ci.CityName,
                             CityCode = ci.CityCode,
                             StateId = s.StateId,
                             StateName = s.StateName,
                             StateCode = s.StateCode,
                             CountryId = co.CountryId,
                             CountryName = co.CountryName,
                             CountryCode = co.CountryCode
                         });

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

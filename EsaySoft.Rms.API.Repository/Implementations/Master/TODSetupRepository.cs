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
    public class TODSetupRepository : Repository<TODSetup>, ITODSetupRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public TODSetupRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get all TOD Setup with filtering, sorting and paging
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<TODSetupDataViewModel>, int)> GetAllTODSetup(BaseSearchShortParams searchParams)
        {
            var _data = await (from tod in _dbContext.TODSetups
                               join dtl in _dbContext.TODSetupDetails on tod.Id equals dtl.TODSetupId
                               where dtl.EffectiveFrom == _dbContext.TODSetupDetails
                                   .Where(d => d.TODSetupId == tod.Id)
                                   .Max(d => d.EffectiveFrom)
                                   && !tod.IsDeleted
                               select new TODSetupDataViewModel
                               {
                                   Id = tod.Id,
                                   TODSysCode = tod.TODSysCode,
                                   TODShortDesc = tod.TODShortDesc,
                                   TODLongDesc = tod.TODLongDesc,
                                   EffectiveFrom = dtl.EffectiveFrom,
                                   EffectiveTo = dtl.EffectiveTo,
                                   StartTime = dtl.StartTime ?? default,
                                   EndTime = dtl.EndTime ?? default,
                                   SequenceNo = tod.SequenceNo,
                                   Duration = dtl.Duration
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
        /// Method to get TOD Setup by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<TODSetup> GetById(int id)
        {
            return await _dbContext.TODSetups.Include(t => t.TODSetupDetails).FirstOrDefaultAsync(t => t.Id == id);
        }

        /// <summary>
        /// Method to get TOD Setup by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<TODSetupViewModel> GetTODSetupById(int id)
        {
            var _data = await (from tod in _dbContext.TODSetups
                               where tod.Id == id
                               select new TODSetupViewModel
                               {
                                   Id = tod.Id,
                                   TODSysCode = tod.TODSysCode,
                                   TODShortDesc = tod.TODShortDesc,
                                   TODLongDesc = tod.TODLongDesc,
                                   SequenceNo = tod.SequenceNo,
                                   CreatedBy = tod.Createdby,
                                   CreatedOn = tod.CreatedOn,
                                   TODSetupDetails = _dbContext.TODSetupDetails
                                       .Where(dtl => dtl.TODSetupId == tod.Id)
                                       .OrderByDescending(dtl => dtl.EffectiveFrom)
                                       .Select(dtl => new TODSetupDetailViewModel
                                       {
                                           Id = dtl.Id,
                                           TODSetupId = dtl.TODSetupId,
                                           EffectiveFrom = dtl.EffectiveFrom,
                                           EffectiveTo = dtl.EffectiveTo,
                                           StartTime = dtl.StartTime,
                                           EndTime = dtl.EndTime,
                                           Duration = dtl.Duration
                                       }).ToList()
                               }).FirstOrDefaultAsync();
            return _data;
        }
    }
}

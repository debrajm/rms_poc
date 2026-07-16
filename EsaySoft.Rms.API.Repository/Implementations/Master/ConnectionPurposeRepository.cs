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
    public class ConnectionPurposeRepository : Repository<ConnectionPurpose>, IConnectionPurposeRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public ConnectionPurposeRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get all consumer purposes
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConnectionPurpose>> GetAllConsumerPurposes()
        {
            return await _dbContext.ConnectionPurposes.Where(cp => !cp.IsDeleted).ToListAsync();
        }

        /// <summary>
        /// Method to get all consumer purposes with pagination and filtering
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<ConnectionPurposeViewModel> dataList, int totalRecords)> GetAllConsumerPurposesAsync(BaseSearchShortParams searchParams)
        {
            var _data = await (from cp in _dbContext.ConnectionPurposes
                              where !cp.IsDeleted
                              select new ConnectionPurposeViewModel
                              {
                                  Id = cp.Id,
                                  Code = cp.Code,
                                  ShortDescription = cp.ShortDescription,
                                  LongDescription = cp.LongDescription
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
        /// Method to get consumer purpose by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConnectionPurpose> GetById(int id)
        {
            return await _dbContext.ConnectionPurposes.FirstOrDefaultAsync(cp => cp.Id == id && !cp.IsDeleted);
        }

        /// <summary>
        /// Method to get consumer purpose view model by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ConnectionPurposeViewModel> GetConsumerPurposeById(int id)
        {
            var _data = await (from cp in _dbContext.ConnectionPurposes
                              where cp.Id == id && !cp.IsDeleted
                              select new ConnectionPurposeViewModel
                              {
                                  Id = cp.Id,
                                  Code = cp.Code,
                                  ShortDescription = cp.ShortDescription,
                                  LongDescription = cp.LongDescription
                              }).FirstOrDefaultAsync();
            return _data;
        }

        /// <summary>
        /// Method to verify if connection purpose code already exists
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> VerifyConnectionPurposeCode(string code, int id)
        {
            return await _dbContext.ConnectionPurposes
                .AnyAsync(cp => cp.Code.ToLower() == code.ToLower() && cp.Id != id && !cp.IsDeleted);
        }

        /// <summary>
        /// Method to verify if connection purpose short description already exists
        /// </summary>
        /// <param name="shortDescription"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> VerifyConnectionPurposeShortDescription(string shortDescription, int id)
        {
            return await _dbContext.ConnectionPurposes
                .AnyAsync(cp => cp.ShortDescription.ToLower() == shortDescription.ToLower() && cp.Id != id && !cp.IsDeleted);
        }
    }
}

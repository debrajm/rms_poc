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
    public class BankRepository : Repository<Bank>, IBankRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public BankRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method for get all banks
        /// </summary>
        /// <returns></returns>
        public async Task<List<Bank>> GetAllBanks()
        {
            return await _dbContext.Banks.Where(b => !b.IsDeleted).ToListAsync();
        }

        /// <summary>
        /// Method for get all banks with pagination and filtering
        /// </summary>
        /// <param name="searchParams"></param>
        /// <returns></returns>
        public async Task<(List<BankViewModel> bankList, int totalRecords)> GetAllBanksAsync(BaseSearchShortParams searchParams)
        {
            var _data = await (from bank in _dbContext.Banks
                               join city in _dbContext.Citys on bank.CityId equals city.CityId into cityJoin
                               from city in cityJoin.DefaultIfEmpty()
                               join state in _dbContext.States on bank.StateId equals state.StateId into stateJoin
                               from state in stateJoin.DefaultIfEmpty()
                               where !bank.IsDeleted && !city.IsDeleted && !state.IsDeleted
                               select new BankViewModel
                               {
                                   Id = bank.Id,
                                   BankSysCode = bank.BankSysCode,
                                   BankName = bank.BankName,
                                   IFSCCode = bank.IFSCCode,
                                   BranchAddress = bank.BranchAddress,
                                   CityId = bank.CityId,
                                   CityName = city != null ? city.CityName : null,
                                   StateId = bank.StateId,
                                   StateName = state != null ? state.StateName : null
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
        /// Method for Bank Master get by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BankViewModel> GetBankById(int id)
        {
            var _data = await (from bank in _dbContext.Banks
                               join city in _dbContext.Citys on bank.CityId equals city.CityId into cityJoin
                               from city in cityJoin.DefaultIfEmpty()
                               join state in _dbContext.States on bank.StateId equals state.StateId into stateJoin
                               from state in stateJoin.DefaultIfEmpty()
                               where bank.Id == id
                               select new BankViewModel
                               {
                                   Id = bank.Id,
                                   BankSysCode = bank.BankSysCode,
                                   BankName = bank.BankName,
                                   IFSCCode = bank.IFSCCode,
                                   BranchAddress = bank.BranchAddress,
                                   CityId = bank.CityId,
                                   CityName = city != null ? city.CityName : null,
                                   StateId = bank.StateId,
                                   StateName = state != null ? state.StateName : null
                               }).FirstOrDefaultAsync();
            return _data;
        }

        /// <summary>
        /// Method for Bank Master get by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Bank> GetById(int id)
        {
            return await _dbContext.Banks.FirstOrDefaultAsync(b => b.Id == id);
        }

        /// <summary>
        /// Method for Verify IFSC Code
        /// </summary>
        /// <param name="ifscCode"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> VerifyBankIFSCCode(string ifscCode, int id)
        {
            return await _dbContext.Banks.AnyAsync(b => b.IFSCCode == ifscCode && b.Id != id && !b.IsDeleted);
        }

        /// <summary>
        /// Method for Verify Bank Sys Code
        /// </summary>
        /// <param name="sysCode"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> VerifyBankSysCode(string sysCode, int id)
        {
            return await _dbContext.Banks.AnyAsync(b => b.BankSysCode == sysCode && b.Id != id && !b.IsDeleted);
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class UtilityCompanyRepository : Repository<UtilityCompany>, IUtilityCompanyRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IGeneticDataProcessService _genericMethodUtility;

        public UtilityCompanyRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService genericMethodUtility) : base(dbContext)
        {
            _dbContext = dbContext;
            _genericMethodUtility = genericMethodUtility;
        }

        /// <summary>
        /// Method to get all utility company
        /// </summary>
        /// <returns></returns>
        public async Task<List<UtilityCompanyViewModel>> GetAllUtilityCompany()
        {
            var _data = await _dbContext.UtilityCompanies.Where(uc => !uc.IsDeleted)
                .Select(uc => new UtilityCompanyViewModel
                {
                    Id = uc.Id,
                    Code = uc.Code,
                    Name = uc.Name
                }).ToListAsync();
            return _data;
        }

        /// <summary>
        /// Method to get utility company by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<UtilityCompany> GetById(int id)
        {
            return await _dbContext.UtilityCompanies.FindAsync(id); 
        }

        /// <summary>
        /// Method to check if code is duplicate
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsDuplicateCode(string code, int id)
        {
            return await _dbContext.UtilityCompanies
                .AnyAsync(uc => uc.Code.ToLower() == code.ToLower() && uc.Id != id && !uc.IsDeleted);
        }

        /// <summary>
        /// Method to check if name is duplicate
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsDuplicateName(string name, int id)
        {
            return await _dbContext.UtilityCompanies
                .AnyAsync(uc => uc.Name.ToLower() == name.ToLower() && uc.Id != id && !uc.IsDeleted);
        }
    }
}
using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using EsaySoft.Rms.API.Utilities.GenericDataProcess;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class UploadedFileDetailRepository : Repository<UploadedFileDetail>, IUploadedFileDetailRepository
    {
        private readonly EsaysoftRmsContext _context;
        protected readonly IGeneticDataProcessService _genericUtility;
        public UploadedFileDetailRepository(EsaysoftRmsContext dbContext, IGeneticDataProcessService geneticDataProcessService) : base(dbContext)
        {
            _context = dbContext;
            _genericUtility = geneticDataProcessService;
        }

        public async Task<UploadedFileDetail?> GetUploadedFileDetailByFileUtilityType(string fileUtilityTpe)
        {
            return await _context.UploadedFileDetails
                .Where(f => f.Success == false && f.FileUtilityType == fileUtilityTpe)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }
    }
}

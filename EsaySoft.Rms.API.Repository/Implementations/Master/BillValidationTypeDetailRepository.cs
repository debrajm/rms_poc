using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class BillValidationTypeDetailRepository : Repository<BillValidationTypeDetail>, IBillValidationTypeDetailRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public BillValidationTypeDetailRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IList<BillValidationTypeDetail>> GetBillValidationTypeDetails(int billValidationTypeId)
        {
            return await _dbContext.BillValidationTypeDetails.Where(x => x.BillValidationTypeId == billValidationTypeId).ToListAsync();
        }
    }
}

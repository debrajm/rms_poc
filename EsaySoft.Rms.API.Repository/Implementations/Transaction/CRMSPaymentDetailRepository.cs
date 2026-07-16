using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Transaction
{
    public class CRMSPaymentDetailRepository : Repository<CRMSPaymentDetail>, ICRMSPaymentDetailRepository
    {
        private readonly EsaysoftRmsContext _dbContext;

        public CRMSPaymentDetailRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Method to get payment detail by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<CRMSPaymentDetail> GetPaymentDetailById(long id)
        {
            return await _dbContext.CRMSPaymentDetails.FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Method to get payment details by payment info id
        /// </summary>
        /// <param name="paymentInfoId"></param>
        /// <returns></returns>
        public async Task<List<CRMSPaymentDetail>> GetPaymentDetailsByPaymentInfoId(int paymentInfoId)
        {
            return await _dbContext.CRMSPaymentDetails
                                   .Where(p => p.CRMSPaymentInfoId == paymentInfoId)
                                   .ToListAsync();
        }


    }
}

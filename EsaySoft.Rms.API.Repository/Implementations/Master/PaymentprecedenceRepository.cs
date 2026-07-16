using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.Implementations.Base;
using EsaySoft.Rms.API.Repository.IRepository.Master;
using Microsoft.EntityFrameworkCore;

namespace EsaySoft.Rms.API.Repository.Implementations.Master
{
    public class PaymentprecedenceRepository : Repository<Paymentprecedence>, IPaymentprecedenceRepository
    {
        private readonly EsaysoftRmsContext _dbContext;
        public PaymentprecedenceRepository(EsaysoftRmsContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Paymentprecedence> GetById(int paymentPrecedenceid)
        {
            return await _dbContext.Paymentprecedences.FirstOrDefaultAsync(s => s.Paymentprecedenceid == paymentPrecedenceid);
        }

        public async Task<List<Paymentprecedence>> GetPaymentprecedences(int tariffCategoryId)
        {
            var _data = await _dbContext.Paymentprecedences.Where(s => s.Tariffcategoryid == tariffCategoryId).ToListAsync();
            return _data;
        }

        /// <summary>
        /// Method for getting payment sequence by category id
        /// </summary>
        /// <param name="tariffCategoryId"></param>
        /// <returns></returns>
        public async Task<List<PaymentPrecedenceViewModel>> GetPaymentSequenceByCategoryId(int tariffCategoryId)
        {
            var _data = await (from pp in _dbContext.Paymentprecedences
                               join tc in _dbContext.Tariffcomponents on pp.Tariffcomponentid equals tc.TariffComponentId
                               where pp.Tariffcategoryid == tariffCategoryId
                               orderby pp.Precedenceno
                               select new PaymentPrecedenceViewModel
                               {
                                   PaymentPrecedenceid = pp.Paymentprecedenceid,
                                   TariffCategoryId = pp.Tariffcategoryid,
                                   TariffComponentId = pp.Tariffcomponentid,
                                   TariffComponentCode = tc.TariffComponentSysCode,
                                   TarriffComponentDesc = tc.TariffComponentLongDesc,
                                   PrecedenceOrder = pp.Precedenceno,
                                   TariffCategoryTariffComponentId = pp.TariffCategoryTariffComponentId
                               }).ToListAsync();

            return _data;
        }
    }
}

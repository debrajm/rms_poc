using EsaySoft.Rms.API.DataAccessLayer.Database;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class CalculateRebateRate
    {
        private readonly EsaysoftRmsContext _dbContext;
        public CalculateRebateRate(EsaysoftRmsContext dbContext)
        {
            _dbContext = dbContext;
        }
 
        public decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, decimal consumeUnitkvah)
        {
            
            var slab_price = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId).Select(x => x.UnitPrice).FirstOrDefault();
            decimal totalBill = Convert.ToDecimal(slab_price);

            return totalBill;
        }
    }
}

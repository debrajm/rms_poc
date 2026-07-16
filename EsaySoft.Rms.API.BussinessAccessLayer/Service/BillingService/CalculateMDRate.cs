using EsaySoft.Rms.API.DataAccessLayer.Database;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class CalculateMDRate
    {
        private readonly EsaysoftRmsContext _dbContext;
        public CalculateMDRate(EsaysoftRmsContext dbContext)
        {
            _dbContext = dbContext;
        }

        public decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, decimal SanctionLoad, decimal mdkvah, decimal mdkwh, decimal powerFactor, int tariffCategoryId, decimal consumeUnitkvah)

        {
            decimal totalBill = 0;
            var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == tariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            var slab_price = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => x.UnitPrice).FirstOrDefault();
            if(powerFactor > 0) 
            {  totalBill = Convert.ToDecimal((SanctionLoad / powerFactor) * slab_price); } 
            else {  totalBill = Convert.ToDecimal((SanctionLoad) * slab_price); }
            
            return totalBill;

        }
    }
}

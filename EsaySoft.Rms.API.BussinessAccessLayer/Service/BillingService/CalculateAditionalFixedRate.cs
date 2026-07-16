using EsaySoft.Rms.API.DataAccessLayer.Database;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class CalculateAditionalFixedRate
    {
        private readonly EsaysoftRmsContext _dbContext;
        public CalculateAditionalFixedRate(EsaysoftRmsContext dbContext)
        {
            _dbContext = dbContext;
        }

        public decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, decimal excessLoadUnit, int TariffCategoryId, decimal consumeUnitkvah)

        {
            var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            var slab_price = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => x.UnitPrice).FirstOrDefault();
            decimal totalBill = Convert.ToDecimal(excessLoadUnit * slab_price);
            //decimal totalBill = Convert.ToDecimal(slab_price);
            return totalBill;
        }
    }

}

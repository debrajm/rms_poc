using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Service.IService.Billing;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class CalculateFixedRate : ICalculateFixedRate
    {
        private readonly EsaysoftRmsContext _dbContext;
        //private readonly IBillingEngineRepository _billingEngineRepository;
        public CalculateFixedRate(EsaysoftRmsContext dbContext)
        {
            _dbContext = dbContext;
        }

        public decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId)
        {
            var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            var slab_price = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => x.UnitPrice).FirstOrDefault();

            decimal totalBill = Convert.ToDecimal(slab_price);
            return totalBill;
        }
        public decimal Calculate_Total_Price(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId,int TariffComponentId, Dictionary<(int? slabId, long compId), 
                                             List<RateslabdetailVM>>? rateSlabDetailsDict)
        {
            decimal slab_price = rateSlabDetailsDict.TryGetValue((RateSlabId, TariffComponentId), out var slabDetails) && slabDetails.Count > 0
                ? slabDetails[0].Unitprice ?? 0
                : 0;
            decimal totalBill = Convert.ToDecimal(slab_price);
            return totalBill;
        }
    }
}

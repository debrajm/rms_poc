using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Billing;
using EsaySoft.Rms.API.Utilities;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class CalculateFlatRate : ICalculateFlatRate
    {
        //private readonly EsaysoftRmsContext _dbContext;
        private readonly IBillingEngineRepository _billingEngineRepository;
        public CalculateFlatRate(IBillingEngineRepository billingEngineRepository)
        {
            //_dbContext = dbContext;
            _billingEngineRepository = billingEngineRepository;
        }

        /*--- For future use ---
        public decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, decimal sanctionload, 
                                           decimal mdkvah, decimal mdKwh, int TariffCategoryId, 
                                           decimal powerFactor, decimal consumeUnitkvah, 
                                           decimal correctionFactor, string uomdesc)
       
        {
            decimal totalBill = 0;
            var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            var dtlSlabRates = _dbContext.Rateslabdetails.Where(i => i.Rateslabid == RateSlabId && i.Componentid == componentId).Select(x => new { x.Unitprice, x.Unittype }).FirstOrDefault();

            if(uomdesc == UOMDescription.kVA.ToString())
            {
                decimal consume_unit_kva = sanctionload / powerFactor;
                totalBill = Convert.ToDecimal(consume_unit_kva * dtlSlabRates.Unitprice);
            }
            else if (uomdesc == UOMDescription.kWh.ToString())
            {
                totalBill = Convert.ToDecimal(ConsumeUnit * dtlSlabRates.Unitprice);
            }
            else
            {
                totalBill = Convert.ToDecimal(ConsumeUnit * dtlSlabRates.Unitprice) * correctionFactor;
            }
                        
            return totalBill;
        }
        */
        public decimal CalculateGasTotalPrice(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId,
                                              decimal correctionFactor, int componentCategoryTypeId)
        {
            decimal totalBill = 0;
            //var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            //var dtlSlabRates = _dbContext.Rateslabdetails.Where(i => i.Rateslabid == RateSlabId && i.Componentid == componentId).Select(x => new { x.Unitprice, x.Unittype }).FirstOrDefault();
            var componentId = _billingEngineRepository.GetComponentAsync(RateSlabId, TariffCategoryId);
            decimal? unitPrice = _billingEngineRepository.GetUnitPriceAsync(RateSlabId, (int)componentId);

            if (componentCategoryTypeId == (int)ComponentCategoryEnum.Tax)
            {
                // per unit tax calculation
                totalBill = Convert.ToDecimal(ConsumeUnit * unitPrice) * correctionFactor;
            }
            else
            {
                totalBill = Convert.ToDecimal(ConsumeUnit * unitPrice) * correctionFactor;
            }
            return totalBill;
        }

        public decimal Calculate_Gas_Total_Price(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId,int TariffComponentId,
                                              decimal correctionFactor, int componentCategoryTypeId,
                                              Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict)

        {
            decimal totalBill = 0;
            // Fast exit
            if (ConsumeUnit <= 0 || RateSlabId <= 0)
                return 0m;

            var componentId =  _billingEngineRepository.GetComponentAsync(RateSlabId, TariffCategoryId);
            decimal? unitPrice = _billingEngineRepository.GetUnitPriceAsync(RateSlabId, (int)componentId);
            totalBill = Convert.ToDecimal(ConsumeUnit * unitPrice) * correctionFactor;
            return totalBill;

            // Lookup slab details from preloaded dictionary
            //if (!rateSlabDetailsDict.TryGetValue((RateSlabId, TariffComponentId), out var slabDetails) ||
            //    slabDetails == null || slabDetails.Count == 0)
            //    return 0m;

            //decimal? unitPrice = rateSlabDetailsDict.TryGetValue((RateSlabId, TariffComponentId), out var slabDetailsList) && slabDetailsList.Count > 0 ? slabDetailsList[0].Unitprice ?? 0 : 0;
            //var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            //decimal? unitPrice = _dbContext.Rateslabdetails.Where(i => i.Rateslabid == RateSlabId && i.Componentid == componentId).Select(x => new { x.Unitprice, x.Unittype }).FirstOrDefault().Unitprice;

            //if (componentCategoryTypeId == (int)ComponentCategoryEnum.Tax)
            //{
            //    // per unit tax calculation
            //    totalBill = Convert.ToDecimal(ConsumeUnit * unitPrice);
            //}
            //else
            //{
            //    totalBill = Convert.ToDecimal(ConsumeUnit * unitPrice) * correctionFactor;
            //}
            //return totalBill;
        }
    }
}

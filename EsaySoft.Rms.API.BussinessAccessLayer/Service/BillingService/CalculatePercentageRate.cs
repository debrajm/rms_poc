using EsaySoft.Rms.API.DataAccessLayer.Database;
using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;
using EsaySoft.Rms.API.Repository.Implementations.Transaction;
using EsaySoft.Rms.API.Repository.IRepository.Transaction;
using EsaySoft.Rms.API.Service.IService.Billing;
using EsaySoft.Rms.API.Utilities;

namespace EsaySoft.Rms.API.Service.Service.BillingService
{
    public class CalculatePercentageRate : ICalculatePercentageRate
    {
        private readonly EsaysoftRmsContext _dbContext;
        private readonly IBillingEngineRepository _billingEngineRepository;
        private readonly ICalculateFlatRate _calculateFlatRate;
        private readonly ICalculateFixedRate _calculateFixedRate;
        private readonly ICalculateSlabRate _calculateSlabRate;

        public CalculatePercentageRate(EsaysoftRmsContext dbContext, IBillingEngineRepository billingEngineRepository,
                                       ICalculateFlatRate calculateFlatRate, ICalculateFixedRate calculateFixedRate,
                                       ICalculateSlabRate calculateSlabRate)
        {
            _dbContext = dbContext;
            _billingEngineRepository = billingEngineRepository;
            _calculateFlatRate = calculateFlatRate;
            _calculateFixedRate = calculateFixedRate;
            _calculateSlabRate = calculateSlabRate;
        }
        //ConsumeUnit, rateSlabId, ecRateSlabId, componentType, tariffCategoryId, kwh1, kwh2, kwh3, kwh4, kwh5, kwh6, kwh7, kwh8, kvah1, kvah2, kvah3, kvah4, kvah5, kvah6, kvah7, kvah8, sanctionload, mdkvah, mdkwh, powerFactor, consumeUnitkvah, correctionFactor, uomdesc
        #region Energy
        public decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, int ecRateSlabId, 
            string componentType, int TariffCategoryId, decimal kwh1, decimal kwh2, decimal kwh3, 
            decimal kwh4, decimal kwh5, decimal kwh6, decimal kwh7, decimal kwh8, decimal kvah1, 
            decimal kvah2, decimal kvah3, decimal kvah4, decimal kvah5, decimal kvah6, 
            decimal kvah7, decimal kvah8, decimal powerFactor, decimal sanctionload, 
            decimal mdkvah, decimal mdkwh, decimal consumeUnitkvah, decimal correctionFactor, 
            string uomdesc, string periodType, string MeterId, int currYear, int currMonth)
        {
            decimal totalCalculatePrice = 0, unit_percentage = 0;
            if(componentType == RateSlabType.VR.ToString())
            {
                // Get calculated EC price
                var billCalculator = new CalculateSlabRate(_dbContext);
                totalCalculatePrice = billCalculator.CalculateTotalPrice(ConsumeUnit, ecRateSlabId, TariffCategoryId, 
                                                                         kwh1, kwh2, kwh3, kwh4, kwh5, kwh6, kwh7, kwh8, 
                                                                         kvah1, kvah2, kvah3, kvah4, kvah5, kvah6, kvah7, 
                                                                         kvah8, consumeUnitkvah, correctionFactor, 
                                                                         periodType, MeterId, currYear, currMonth);
            }
            else if(componentType == RateSlabType.FL.ToString())
            {
                // Get calculated Flat price
                //var billCalculator = new CalculateFlatRate(_dbContext);
                //totalCalculatePrice = billCalculator.CalculateTotalPrice(ConsumeUnit, ecRateSlabId, sanctionload, mdkvah, mdkwh, TariffCategoryId, powerFactor, consumeUnitkvah, correctionFactor, uomdesc);
            }
            else if (componentType == RateSlabType.FX.ToString())
            {
                // Get calculated Fixed price
                var billCalculator = new CalculateFixedRate(_dbContext);
                totalCalculatePrice = billCalculator.CalculateTotalPrice(ConsumeUnit, RateSlabId, TariffCategoryId);
            }
            // Get percentage value
            var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            unit_percentage = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => x.UnitPercentage).FirstOrDefault().Value;
            decimal totalBill = (totalCalculatePrice * (unit_percentage/100));
            return totalBill;
        }
       
        #endregion

        #region Gas
        public decimal CalculateGasTotalPrice(decimal ConsumeUnit, int RateSlabId, int ecRateSlabId,
            string componentType, int TariffCategoryId, decimal correctionFactor,
            string uomdesc, string periodType, string MeterId, int currYear, int currMonth, int componentCategoryTypeId)
        {
            decimal totalCalculatePrice = 0, unit_percentage = 0;
            if (componentType == RateSlabType.VR.ToString())
            {
                // Get calculated VR price
                var billCalculator = new CalculateSlabRate(_dbContext);
                var (data, totalPrice) = billCalculator.CalculateGasTotalPrice(ConsumeUnit, ecRateSlabId, TariffCategoryId,
                                                                         correctionFactor, MeterId, currYear, currMonth);

                totalCalculatePrice = totalPrice;
            }
            else if (componentType == RateSlabType.FL.ToString())
            {
                // Get calculated Flat price
                var billCalculator = new CalculateFlatRate(_billingEngineRepository);
                totalCalculatePrice = billCalculator.CalculateGasTotalPrice(ConsumeUnit, ecRateSlabId, TariffCategoryId, correctionFactor, componentCategoryTypeId);
            }
            else if (componentType == RateSlabType.FX.ToString())
            {
                // Get calculated Fixed price
                var billCalculator = new CalculateFixedRate(_dbContext);
                totalCalculatePrice = billCalculator.CalculateTotalPrice(ConsumeUnit, RateSlabId, TariffCategoryId);
            }
            // Get percentage value
            var componentId = _dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            unit_percentage = _dbContext.Rateslabdetails.Where(i => i.RateSlabId == RateSlabId && i.ComponentId == componentId).Select(x => x.UnitPercentage).FirstOrDefault().Value;
            decimal totalBill = (totalCalculatePrice * (unit_percentage / 100));
            return totalBill;
        }
        
        public decimal Calculate_Gas_Total_Price_1(decimal ConsumeUnit, int RateSlabId, int ecRateSlabId,
                    string componentType, int TariffCategoryId,int TariffComponentId, decimal correctionFactor, string uomdesc, 
                    string periodType, string MeterId, int currYear, int currMonth, int componentCategoryTypeId,
                    List<Meterreading> meterReadings, Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                    List<Rateslabdetail>? rateSlabDetails, 
                    Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
                    Dictionary<int?, long>? componentIdByRateSlab)
        {
            decimal totalCalculatePrice = 0, unit_percentage = 0;
            if (componentType == RateSlabType.VR.ToString())
            {
                // Get calculated VR price
                var (data, totalPrice) = _calculateSlabRate.Calculate_Gas_Total_Price_1(
                                                                            ConsumeUnit, ecRateSlabId,
                                                                            TariffCategoryId, correctionFactor,currYear, currMonth,
                                                                            meterReadings, meterReadingsByMeterDict,
                                                                            rateSlabDetailsDict, componentIdByRateSlab
                                                                            );
                totalCalculatePrice = totalPrice;
            }
            else if (componentType == RateSlabType.FL.ToString())
            {
                // Get calculated Flat price
                var billCalculator = new CalculateFlatRate(_billingEngineRepository);
                totalCalculatePrice = _calculateFlatRate.Calculate_Gas_Total_Price(ConsumeUnit, ecRateSlabId, TariffCategoryId, TariffComponentId, correctionFactor, componentCategoryTypeId, rateSlabDetailsDict);
            }
            else if (componentType == RateSlabType.FX.ToString())
            {
                // Get calculated Fixed price
                var billCalculator = new CalculateFixedRate(_dbContext);
                totalCalculatePrice = _calculateFixedRate.Calculate_Total_Price(ConsumeUnit, RateSlabId, TariffCategoryId,TariffComponentId, rateSlabDetailsDict);
            }
            // Get percentage value
            unit_percentage = rateSlabDetails.Where(i => i.RateSlabId == RateSlabId).Select(x => x.UnitPercentage).FirstOrDefault().Value;
            decimal totalBill = (totalCalculatePrice * (unit_percentage / 100));
            return totalBill;
        }


        //=============================================
        //-------Percentage Rate Calculation------------
        //=============================================
        // Optimized, small-helper split version of Calculate_Gas_Total_Price.
        public decimal Calculate_Gas_Total_Price(
                decimal consumeUnit,
                int rateSlabId,
                int ecRateSlabId,
                string componentType,
                int tariffCategoryId,
                int tariffComponentId,
                decimal correctionFactor,
                string uomdesc,
                string periodType,
                string meterId,
                int currYear,
                int currMonth,
                int componentCategoryTypeId,
                List<Meterreading> meterReadings,
                Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                List<Rateslabdetail>? rateSlabDetails,
                Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
                Dictionary<int?, long>? componentIdByRateSlab)
        {
            // 1) Compute base component amount (VR/FL/FX) using passed calculator instances (no new DB-backed instances).
            var baseAmount = ComputeComponentBaseAmount(
                consumeUnit, rateSlabId, ecRateSlabId, componentType,
                tariffCategoryId, tariffComponentId, correctionFactor,
                uomdesc, periodType, meterId, currYear, currMonth, componentCategoryTypeId,
                meterReadings, meterReadingsByMeterDict, rateSlabDetailsDict, componentIdByRateSlab);

            // 2) Get unit percentage for this rateSlabId using preloaded dictionaries (fast path) and fallback to list scan.
            var unitPct = GetUnitPercentage(rateSlabId, tariffComponentId, rateSlabDetailsDict, componentIdByRateSlab, rateSlabDetails);

            // 3) Final percentage price
            if (unitPct <= 0m || baseAmount == 0m) return 0m;

            return Decimal.Multiply(baseAmount, unitPct / 100m);
        }

        // Compute base component price depending on slab type - uses calculators passed in (no new DbContext allocations here).
        private decimal ComputeComponentBaseAmount(
            decimal consumeUnit,
            int rateSlabId,
            int ecRateSlabId,
            string componentType,
            int tariffCategoryId,
            int tariffComponentId,
            decimal correctionFactor,
            string uomdesc,
            string periodType,
            string meterId,
            int currYear,
            int currMonth,
            int componentCategoryTypeId,
            List<Meterreading>? meterReadings,
            Dictionary<string, List<Meterreading>>? meterReadingsByMeterDict,
            Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
            Dictionary<int?, long>? componentIdByRateSlab)
        {
            // Slab Rate Calculation
            if (string.Equals(componentType, RateSlabType.VR.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                // slabCalc returns (List<DetailSlabRate>, decimal)
                var (slabs, total) = _calculateSlabRate.Calculate_Gas_Total_Price(
                        consumeUnit,
                        ecRateSlabId,
                        tariffCategoryId,
                        correctionFactor,
                        currYear,
                        currMonth,
                        meterReadings ?? new List<Meterreading>(),
                        meterReadingsByMeterDict ?? new Dictionary<string, List<Meterreading>>(),
                        rateSlabDetailsDict ?? new Dictionary<(int?, long), List<RateslabdetailVM>>(),
                        componentIdByRateSlab ?? new Dictionary<int?, long>());
                return total;
            }
            // Flat Rate Calculation
            if (string.Equals(componentType, RateSlabType.FL.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                // Use the provided flatCalc (expects preloaded dicts when needed)
                return _calculateFlatRate.Calculate_Gas_Total_Price(
                        consumeUnit, 
                        ecRateSlabId,
                        tariffCategoryId,
                        tariffComponentId,
                        correctionFactor,
                        componentCategoryTypeId, 
                        rateSlabDetailsDict);
            }
            // Fixed Rate Calculation
            if (string.Equals(componentType, RateSlabType.FX.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                // Use provided fixedCalc
                return _calculateFixedRate.Calculate_Total_Price(
                    consumeUnit,
                    rateSlabId,
                    tariffCategoryId,
                    tariffComponentId,
                    rateSlabDetailsDict);
            }

            // Unknown slab type => 0
            return 0m;
        }

        // Resolve unit percentage in the fastest possible way:
        // 1) try rateSlabDetailsDict using componentIdByRateSlab mapping
        // 2) fallback to scanning rateSlabDetails list (lightweight loop)
        private static decimal GetUnitPercentage(
            int rateSlabId,
            int tariffComponentId,
            Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
            Dictionary<int?, long>? componentIdByRateSlab,
            List<Rateslabdetail>? rateSlabDetails)
        {
            decimal unitPct = 0m;

            if (rateSlabDetailsDict != null && componentIdByRateSlab != null)
            {
                if (componentIdByRateSlab.TryGetValue(rateSlabId, out var compId))
                {
                    if (rateSlabDetailsDict.TryGetValue((rateSlabId, compId), out var vmList) && vmList != null && vmList.Count > 0)
                    {
                        // RateslabdetailVM.UnitPercent may be null
                        unitPct = vmList[0].UnitPercent ?? 0m;
                        return unitPct;
                    }
                }
            }

            if (rateSlabDetails != null)
            {
                // simple for loop is faster and alloc-free compared to LINQ on hot path
                for (int i = 0; i < rateSlabDetails.Count; i++)
                {
                    var r = rateSlabDetails[i];
                    if (r.RateSlabId == rateSlabId)
                    {
                        unitPct = r.UnitPercentage ?? 0m;
                        return unitPct;
                    }
                }
            }

            return 0m;
        }

        #endregion

        #region GasSimulator
        public decimal CalculateGasSimulatorTotalPrice(decimal ConsumeUnit, decimal TotalReading, int RateSlabId, int ecRateSlabId, int TariffCategoryId, decimal mf, string componentType, int componentCategoryTypeId)
        {
            decimal totalCalculatePrice = 0, unit_percentage = 0;
            if (componentType == RateSlabType.VR.ToString())
            {
                // Get calculated VR price
                var billCalculator = new CalculateSlabRate(_dbContext);
                var (data, totalPrice) = billCalculator.CalculateGasSimulatorTotalPrice(ConsumeUnit, TotalReading, ecRateSlabId, TariffCategoryId, mf);
                totalCalculatePrice = totalPrice;
            }
            else if (componentType == RateSlabType.FL.ToString())
            {
                // Get calculated Flat price
                var billCalculator = new CalculateFlatRate(_billingEngineRepository);
                totalCalculatePrice = billCalculator.CalculateGasTotalPrice(ConsumeUnit, ecRateSlabId, TariffCategoryId, mf, componentCategoryTypeId);
            }
            else if (componentType == RateSlabType.FX.ToString())
            {
                // Get calculated Fixed price
                var billCalculator = new CalculateFixedRate(_dbContext);
                totalCalculatePrice = billCalculator.CalculateTotalPrice(ConsumeUnit, ecRateSlabId, TariffCategoryId);
            }
            // Get percentage value
            var componentId = _billingEngineRepository.GetComponentAsync(RateSlabId, TariffCategoryId);
            //_dbContext.Tariffcomponentcategoryrateslabs.Where(i => i.Rateslabid == RateSlabId && i.Tariffcategoryid == TariffCategoryId).Select(x => x.Tariffcomponentid).FirstOrDefault();
            unit_percentage = _billingEngineRepository.GetUnitPercentageAsync(RateSlabId, componentId)!.Value;
            //_dbContext.Rateslabdetails.Where(i => i.Rateslabid == RateSlabId && i.Componentid == componentId).Select(x => x.Unitpercentage).FirstOrDefault().Value;
            decimal totalBill = (totalCalculatePrice * (unit_percentage / 100));
            return totalBill;
        }
        #endregion
    }
}

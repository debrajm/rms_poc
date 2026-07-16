using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Service.Service.BillingService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Billing
{
    public interface ICalculatePercentageRate
    {
        decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, int ecRateSlabId,
            string componentType, int TariffCategoryId, decimal kwh1, decimal kwh2, decimal kwh3,
            decimal kwh4, decimal kwh5, decimal kwh6, decimal kwh7, decimal kwh8, decimal kvah1,
            decimal kvah2, decimal kvah3, decimal kvah4, decimal kvah5, decimal kvah6,
            decimal kvah7, decimal kvah8, decimal powerFactor, decimal sanctionload,
            decimal mdkvah, decimal mdkwh, decimal consumeUnitkvah, decimal correctionFactor,
            string uomdesc, string periodType, string MeterId, int currYear, int currMonth);

        decimal CalculateGasTotalPrice(decimal ConsumeUnit, int RateSlabId, int ecRateSlabId,
            string componentType, int TariffCategoryId, decimal correctionFactor,
            string uomdesc, string periodType, string MeterId, int currYear, int currMonth, int componentCategoryTypeId);

        decimal Calculate_Gas_Total_Price_1(decimal ConsumeUnit, int RateSlabId, int ecRateSlabId,
                    string componentType, int TariffCategoryId, int TariffComponentId, decimal correctionFactor, string uomdesc,
                    string periodType, string MeterId, int currYear, int currMonth, int componentCategoryTypeId,
                    List<Meterreading> meterReadings, Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                    List<Rateslabdetail>? rateSlabDetails,
                    Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
                    Dictionary<int?, long>? componentIdByRateSlab);

        decimal Calculate_Gas_Total_Price(decimal consumeUnit, int rateSlabId, int ecRateSlabId, string componentType,
                int tariffCategoryId,int tariffComponentId, decimal correctionFactor, string uomdesc,
                string periodType, string meterId, int currYear, int currMonth, int componentCategoryTypeId,
                List<Meterreading> meterReadings, Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                List<Rateslabdetail>? rateSlabDetails, Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
                Dictionary<int?, long>? componentIdByRateSlab);
        decimal CalculateGasSimulatorTotalPrice(decimal consumeUnit, decimal totalReading, 
                                                int rateSlabId, int ecRateSlabId, int tariffCategoryId, 
                                                decimal mf, string? componentType, int componentCategoryTypeId);
    }
}

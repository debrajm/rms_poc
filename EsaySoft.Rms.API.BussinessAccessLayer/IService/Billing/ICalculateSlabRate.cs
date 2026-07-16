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
    public interface ICalculateSlabRate
    {
        decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId,
                                           int tariffCategoryId, decimal kwh1, decimal kwh2, decimal kwh3, decimal kwh4,
                                           decimal kwh5, decimal kwh6, decimal kwh7, decimal kwh8, decimal kvah1,
                                           decimal kvah2, decimal kvah3, decimal kvah4, decimal kvah5, decimal kvah6,
                                           decimal kvah7, decimal kvah8, decimal consumeUnitkvah, decimal correctionFactor,
                                           string periodType, string MeterId, int currYear, int currMonth);

        (List<DetailSlabRate>, decimal) CalculateGasTotalPrice(decimal ConsumeUnit, int RateSlabId,
                                              int tariffCategoryId, decimal correctionFactor,
                                              string MeterId, int currYear, int currMonth);

        (List<DetailSlabRate>, decimal) Calculate_Gas_Total_Price_Old(decimal consumeUnit, int rateSlabId,
                                                                         int tariffCategoryId, decimal correctionFactor,
                                                                         decimal prevCumulative, decimal currCumulative,
                                                                         List<Rateslabdetail>? rateslabDetails,
                                                                         Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict);

        (List<DetailSlabRate>, decimal) Calculate_Gas_Total_Price_1(decimal consumeUnit, int rateSlabId,
                                                                        int tariffCategoryId, decimal correctionFactor, int yearId, int monthId,
                                                                        List<Meterreading> meterReadings, Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                                                                        Dictionary<(int? slabId, long compId), List<RateslabdetailVM>> rateSlabDetailsDict,
                                                                        Dictionary<int?, long> componentIdByRateSlab);

        (List<DetailSlabRate>, decimal) Calculate_Gas_Total_Price(decimal consumeUnit, int rateSlabId, int tariffCategoryId,
                                                                    decimal correctionFactor, int yearId, int monthId,
                                                                    List<Meterreading> meterReadings,
                                                                    Dictionary<string, List<Meterreading>> meterReadingsByMeter,
                                                                    Dictionary<(int? slabId, long compId), List<RateslabdetailVM>> rateSlabDetailsDict,
                                                                    Dictionary<int?, long> componentIdByRateSlab);



    }
}

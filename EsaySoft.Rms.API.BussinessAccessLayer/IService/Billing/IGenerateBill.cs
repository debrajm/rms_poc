using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Transaction;

namespace EsaySoft.Rms.API.Service.IService.Billing
{
    public interface IGenerateBill
    {
        List<FinalBillModel> CalculateBillAmount(long conId, string consumerName,
                                                        decimal ConsumeUnit, List<RateChartModelViewModel> ratecharts,
                                                        int tc_id, bool isPFRuleApplied, decimal powerFactor,
                                                        decimal sanctionload, decimal mdkvah, decimal mdkwh,
                                                        decimal kwh1, decimal kwh2, decimal kwh3, decimal kwh4,
                                                        decimal kwh5, decimal kwh6, decimal kwh7, decimal kwh8,
                                                        decimal kvah1, decimal kvah2, decimal kvah3, decimal kvah4,
                                                        decimal kvah5, decimal kvah6, decimal kvah7, decimal kvah8,
                                                        decimal consumeUnitkvah, decimal correctionFactor,
                                                        int DivId, int SubDivId, int BillGrId, string MeterId,
                                                        int currYear, int currMonth, int monthId);

        (List<FinalBillModel>, List<DetailSlabRate>) CalculateGasBillAmount(long conId,
                                                        decimal ConsumeUnit, List<RateChartModelViewModel> ratecharts,
                                                        int tc_id, decimal correctionFactor,
                                                        int DivId, int SubDivId, int BillGrId, string MeterId,
                                                        int yearId, int monthId);

        (List<FinalBillModel>, List<DetailSlabRate>) Calculate_Gas_Bill_Amount(
                long conId, decimal ConsumeUnit, List<RateChartModelViewModel> ratecharts,
                int? tc_id, decimal correctionFactor, int adminHierarchyId,
                int BillGrId, string MeterId, int yearId, int monthId,
                List<Meterreading> meterReadings, Dictionary<int, string>? lookupDict,
                List<RebateTariffMappingVM>? componentRebateList,
                Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict,
                Dictionary<string, List<Meterreading>> meterReadingsByMeterDict,
                Dictionary<int?, long>? componentIdByRateSlab,
                List<Rateslabdetail>? rateSlabDetails,
                List<TariffRebateVM>? tariffRebateList,
                List<ConsumerUnitDto>? consumerList,
                Dictionary<long, int> consumerStatusDict,
                Dictionary<int, List<TariffCategoryViewModel>> tariffCategoriesDict);

        (List<FinalBillModel>, List<DetailSlabRate>) SimulatorCalculateGasBillAmount(decimal ConsumeUnit, decimal TotalReading,
                                                            List<RateChartModelViewModel> ratecharts,
                                                            int tc_id, decimal mf);
    }
}

using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Service.Service.BillingService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Billing
{
    public interface ICalculateFlatRate
    {
        decimal CalculateGasTotalPrice(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId,
                                              decimal correctionFactor, int componentCategoryTypeId);

        decimal Calculate_Gas_Total_Price(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId, int TariffComponentId,
                                              decimal correctionFactor, int componentCategoryTypeId,
                                              Dictionary<(int? slabId, long compId), List<RateslabdetailVM>>? rateSlabDetailsDict);
    }
}

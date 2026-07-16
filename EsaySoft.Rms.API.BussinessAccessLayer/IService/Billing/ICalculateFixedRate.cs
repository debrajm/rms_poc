using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master;
using EsaySoft.Rms.API.Service.Service.BillingService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.Service.IService.Billing
{
    public interface ICalculateFixedRate
    {
        decimal CalculateTotalPrice(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId);
        decimal Calculate_Total_Price(decimal ConsumeUnit, int RateSlabId, int TariffCategoryId, int TariffComponentId, Dictionary<(int? slabId, long compId),
                                             List<RateslabdetailVM>>? rateSlabDetailsDict);
    }
}

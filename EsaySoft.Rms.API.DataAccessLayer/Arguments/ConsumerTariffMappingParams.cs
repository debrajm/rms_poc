using Microsoft.AspNetCore.Http;

namespace EsaySoft.Rms.API.DataAccessLayer.Arguments
{
    public class ConsumerTariffMappingParams
    {
        public int BillGrpId { get; set; }
        public int TariffCategoryId { get; set; }
        public int SupplyTypeId { get; set; }
    }
}

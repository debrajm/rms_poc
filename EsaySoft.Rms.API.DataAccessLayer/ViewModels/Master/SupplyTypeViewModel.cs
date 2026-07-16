using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class SupplyTypeViewModel : BaseModel
    {
        public int Supplytypeid { get; set; }

        public Guid? Supplytypealtid { get; set; }

        public string? Supplytypesyscode { get; set; }

        public string? Supplytypeshortdesc { get; set; }

        public string? Supplytypelongdesc { get; set; }

        public int Serviceid { get; set; }
        public int TotalRowNo { get; set; }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.ViewModels.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class TariffCategoryViewModel : BaseModel
    {
        public int Tariffcategoryid { get; set; }

        public string? Tariffcategorysyscode { get; set; }

        public string? Tariffcategoryshortdesc { get; set; }

        public string? Tariffcategorylongdesc { get; set; }

        public int? Supplytypeid { get; set; }

        public bool? Isslab { get; set; }

        //public bool Isactive { get; set; }

        public Guid? Tariffcategoryaltid { get; set; }

        public string? Supplytypesyscode { get; set; }

        public DateTime Startdate { get; set; }

        public DateTime Enddate { get; set; }

        public string? Supplytypeshortdesc { get; set; }

        public string? Supplytypelongdesc { get; set; }

        public decimal Powerfactor { get; set; }
        public string? Loadtype { get; set; }

        public int Serviceid { get; set; }
        public int TotalRowNo { get; set; }
        public int? PrepaidPostpaidType { get; set; }
        public string? PrepaidPostpaidDesc { get; set; }
        public long? LedgerId { get; set; }
        public string? LedgerDesc { get; set; }
        public int Noofdays { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryDesc { get; set; }
        public int DueDayBasis { get; set; }
        public string? DueDayBasisDesc { get; set; }
        public int DueDay { get; set; }
    }
}

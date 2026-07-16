using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

public class Monthlypaymentprocessdetail : BaseEntity
{
    public long Monthlypaymentprocessdetailid { get; set; }

    public long? Monthlypaymentprocessid { get; set; }

    public long? Paymentcollectionid { get; set; }

    public int? Tariffcategoryid { get; set; }

    public long? Tariffcomponentid { get; set; }

    public decimal? Componentamount { get; set; }

    public decimal? Componentpaidamount { get; set; }

    public decimal? Componentdueamount { get; set; }

    public decimal? Totaladjustmentamount { get; set; }

    public DateTime? Paymentadjustmentdate { get; set; }
    public string? Paymentprocessstatus { get; set; }
    public virtual Monthlypaymentprocess? Monthlypaymentprocess { get; set; }
}

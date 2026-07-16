using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;

public class Monthlypaymentprocess : BaseEntity
{
    public long Monthlypaymentprocessid { get; set; }

    public long? Paymentcollectionid { get; set; }

    public int? Monthlypaymentprocessmonth { get; set; }

    public int? Monthlypaymentprocessyear { get; set; }

    public long? Consumerid { get; set; }

    public int? Divisionid { get; set; }

    public int? Subdivisionid { get; set; }

    public int? Billinggroupid { get; set; }

    public int? Tariffcategoryid { get; set; }

    public decimal? Payableamount { get; set; }

    public decimal? Paidamount { get; set; }

    public decimal? Dueamount { get; set; }

    public string? Paymentprocessstatus { get; set; }

    public decimal? Totaladjustmentamount { get; set; }

    public DateTime? Paymentprocessdate { get; set; }
    public int? Finyearid { get; set; }
    public int? Finyeardetailid { get; set; }
    public virtual ICollection<Monthlypaymentprocessdetail> Monthlypaymentprocessdetails { get; set; } = new List<Monthlypaymentprocessdetail>();

    public virtual Paymentcollection? Paymentcollection { get; set; }
}

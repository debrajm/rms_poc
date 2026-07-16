using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{

    public  class TemptransbillArchival : BaseEntity
    {
        public long Id { get; set; }

        public long? Refid { get; set; }

        public int? Consumerid { get; set; }

        public string? Consumername { get; set; }

        public string? Tariffcategorydesc { get; set; }

        public string? Tariffcomponentlongdesc { get; set; }

        public string? Slabtype { get; set; }

        public int? Minunit { get; set; }

        public int? Maxunit { get; set; }

        public decimal? Unitprice { get; set; }

        public bool? Ismmfcadd { get; set; }

        public bool? Isamfcadd { get; set; }

        public decimal? Totalprice { get; set; }

        public decimal? Totalenergycharge { get; set; }

        public decimal? Totalbillamount { get; set; }

        public string? Billstatus { get; set; }

        public decimal? Unitconsume { get; set; }

        public string? Yearmonth { get; set; }

        public string? Divisiondesc { get; set; }

        public string? Subdivisiondesc { get; set; }

        public string? Billinggroupdesc { get; set; }

        public int? Tariffcategoryid { get; set; }

        public long? Tariffcomponentid { get; set; }

        public int? Divisionid { get; set; }

        public int? Subdivisionid { get; set; }

        public int? Billinggroupid { get; set; }

        public int? Sectionid { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public bool IsCancelled { get; set; }
        public int CancelledBy { get; set; }
        public string? CancelReason { get; set; }
        public int CancelReasonId { get; set; }
        public string? CancelOtherReason { get; set; }
        public DateTime? BillDueDate { get; set; }
        public DateTime? BillDate { get; set; }
    }
}

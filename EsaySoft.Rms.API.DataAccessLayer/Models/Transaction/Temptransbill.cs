using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Transaction
{

    public  class Temptransbill : BaseEntity
    {
        public long Id { get; set; }

        public long? Refid { get; set; }

        public long? Consumerid { get; set; }

        public string Consumername { get; set; } = string.Empty;

        public string Tariffcategorydesc { get; set; } = string.Empty;

        public string Tariffcomponentlongdesc { get; set; } = string.Empty;

        public string Slabtype { get; set; } = string.Empty;

        public decimal? Minunit { get; set; }

        public decimal? Maxunit { get; set; }

        public decimal? Unitprice { get; set; }

        public bool? Ismmfcadd { get; set; }

        public bool? Isamfcadd { get; set; }

        public decimal? Totalprice { get; set; }

        public decimal? Totalenergycharge { get; set; }

        public decimal? Totalbillamount { get; set; }

        public string Billstatus { get; set; } = string.Empty;

        public decimal? Unitconsume { get; set; }

        public string Yearmonth { get; set; } = string.Empty;

        public string Divisiondesc { get; set; } = string.Empty;

        public string Subdivisiondesc { get; set; } = string.Empty;

        public string Billinggroupdesc { get; set; } = string.Empty;

        public int? Tariffcategoryid { get; set; }

        public long? Tariffcomponentid { get; set; }

        public int? Divisionid { get; set; }

        public int? Subdivisionid { get; set; }

        public int? Billinggroupid { get; set; }

        public int? Sectionid { get; set; }
        public int? Finyearid { get; set; }
        public int? Finyeardetailid { get; set; }
        public int? Rebateid { get; set; }
        public decimal? Rebateamount { get; set; }
        public string? CancelReason { get; set; }
        public string? CancelOtherReason { get; set; }
        public int? CancelReasonId { get; set; }
        public DateTime? BillDueDate { get; set; }
        public DateTime? BillDate { get; set; }
    }
}

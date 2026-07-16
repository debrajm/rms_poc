namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class LedgerViewModel
    {
        public long Ledgerid { get; set; }
        public Guid Ledgeraltid { get; set; }
        public string? Ledgersyscode { get; set; }
        public string? Ledgershortdesc { get; set; }
        public string? Ledgerlongdesc { get; set; }
        public long? Ledgerparentid { get; set; }
        public bool Isgeneralledger { get; set; }
        public int? Serviceid { get; set; }
        public DateTime? Createddate { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Updateddate { get; set; }
        public string? Updatedby { get; set; }
        public bool? Isactive { get; set; }

        public bool? Isdelete { get; set; }
        public int TotalRowNo { get; set; }
    }
}

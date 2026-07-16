namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ProcessMasterDetailViewModel
    {
        public long Id { get; set; }

        public long Processcreationid { get; set; }

        public string? Processdetailname { get; set; }

        public DateTime? Startdate { get; set; }

        public TimeOnly? Starttime { get; set; }

        public bool? Isactive { get; set; }

        public DateTime? Createdon { get; set; }

        public string? Createdby { get; set; }

        public DateTime? Updateddon { get; set; }

        public string? Updatedby { get; set; }

        public string? ProcessTypeName { get; set; }
        public DateTime? CustomeStartdate { get; set; }

        public TimeOnly? CustomeStarttime { get; set; }

        public string? ProcessStatus { get; set; }
        public string? ErrorReason { get; set; }
        public string? BillingGroup { get; set; }

        public int? Finyeardetailid { get; set; }
    }
}

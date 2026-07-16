namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class ProcessMasterViewModel
    {
        public long Id { get; set; }

        public int Calendaryearid { get; set; }

        public int Processtypeid { get; set; }

        public int Processtypesettingid { get; set; }

        public long? Billinggroupid { get; set; }
        public string? BillinggroupNames { get; set; }

        public string? Processname { get; set; }

        public int? Startdayofmonth { get; set; }

        public TimeOnly? Starttime { get; set; }
        public int Starthr { get; set; }
        public int Startmin { get; set; }

        public bool? Isactive { get; set; }

        public DateTime? Createdon { get; set; }

        public string? Createdby { get; set; }

        public DateTime? Updateddon { get; set; }

        public string? Updatedby { get; set; }
        public string? Calendaryear { get; set; }

        public int TotalRowNo { get; set; }
        public string? ProcessTypeName { get; set; }
        public int Year { get; set; }
        public int? ProcessType_Id { get; set; }

        public int? Cutoffday { get; set; }
        public int? StartDay { get; set; }

        public int? Startdayofffset { get; set; }

        public int? Enddayoffset { get; set; }
        public bool? IsAutomated { get; set; }

        public bool? RunTillEndOffset { get; set; }

        public int? Finyearid { get; set; }

        public string? AdminHierarchy { get; set; }
        public string? ParentAdminHierarchy { get; set; }

        public List<ProcessMasterDetailViewModel>? lstProcessDetails { get; set; }
    }

    public class ProcessDataDateWiseViewModel
    {
        public int Count { get; set; }
        public DateTime? ProcessDate { get; set; }
    }
}

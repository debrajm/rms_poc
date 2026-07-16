namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class AdminHierarchyContactsViewModel
    {
        public int AdminhierarchyContactId { get; set; }

        public int Adminhierarchyid { get; set; }

        public string? ContactPersonName { get; set; }

        public string? ContactPersonDesignation { get; set; }

        public string? ContactPersonEmail { get; set; }

        public string? ContactPersonPhone { get; set; }

        public DateTime? Createddate { get; set; }

        public string? Createdby { get; set; }

        public DateTime? Updateddate { get; set; }

        public string? Updatedby { get; set; }

        public bool? Isactive { get; set; }

        public bool? Isdelete { get; set; }
    }
}

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class LookupViewModelV2: LookupViewModel
    {
        public string? ParentSysCode { get; set; }
    }
    public class LookupViewModel
    {
        public int Id { get; set; }

        public string? Syscode { get; set; }

        public string? Shortdescription { get; set; }

        public string? Longdescription { get; set; }

        public string? Lookupcategory { get; set; }

        public int? Lookupvalue { get; set; }

        public int? Sortorder { get; set; }

        public int? Parentid { get; set; }

        public bool Isdelete { get; set; }

        public string? LocaleCode { get; set; }
    }
}


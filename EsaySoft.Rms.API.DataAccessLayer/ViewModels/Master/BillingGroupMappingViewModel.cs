using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.ViewModels.Master
{
    public class BillingGroupMappingViewModel 
    {
        public long Billinggroupmappingid { get; set; }
        public long Billinggroupid { get; set; }
        public string? BillinggroupType { get; set; }
        public string? BillGroupDesciption { get; set; }
        public int Adminhierarchyid { get; set; }
        public string? AdminHierarchyType { get; set; }
        public int ParentAdminhierarchyid { get; set; }
        public string? ParentAdminHierarchyType { get; set; }
        public int? Supplytypeid { get; set; }
        public string? Supplytypesyscode { get; set; }
        public int TotalRowNo { get; set; }
        public int? TopParentAdminHierarchyId { get; set; }
        public string? TopParentAdminHierarchyType { get; set; }
        public string? AdminHierarchyCaption { get; set; }
        public string? ParentAdminHierarchyCaption { get; set; }
        public string? TopParentAdminHierarchyCaption { get; set; }

    }
    public class BillingGroupMappingInfoViewModel
    {
        public long Billinggroupmappingid { get; set; }
        public long Billinggroupid { get; set; }
        public string? BillinggroupSyscode { get; set; }
        public int Adminhierarchyid { get; set; }
        public string? AdminHierarchySyscode { get; set; }
        public int? Supplytypeid { get; set; }
        public string? Supplytypesyscode { get; set; }
    }
}

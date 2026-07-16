using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master
{
    public class BillingGroupMapping : BaseEntity
    {
        public long Billinggroupmappingid { get; set; }

        public long Billinggroupid { get; set; }

        public int Adminhierarchyid { get; set; }

        public int ParentAdminhierarchyid { get; set; }
        public int? Supplytypeid { get; set; }
        public Billinggroup? Billinggroup { get; set; }

        public Adminhierarchy? Adminhierarchy { get; set; }
        public Adminhierarchy? ParentAdminhierarchy { get; set; }
    }
}

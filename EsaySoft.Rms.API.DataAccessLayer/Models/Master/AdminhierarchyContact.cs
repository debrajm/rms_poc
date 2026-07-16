using EsaySoft.Rms.API.DataAccessLayer.Models.Base;

namespace EsaySoft.Rms.API.DataAccessLayer.Models.Master;

public class AdminhierarchyContact : BaseEntity
{
    public int AdminhierarchyContactId { get; set; }

    public int Adminhierarchyid { get; set; }

    public string? ContactPersonName { get; set; }

    public string? ContactPersonDesignation { get; set; }

    public string? ContactPersonEmail { get; set; }

    public string? ContactPersonPhone { get; set; }

    public Adminhierarchy? Adminhierarchy { get; set; }
}

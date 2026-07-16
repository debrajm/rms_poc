namespace EsaySoft.Rms.API.DataAccessLayer.Models.Base
{
    public class BaseEntityModel
    {
        public DateTime CreatedOn { get; set; }

        public string? Createdby { get; set; }

        public DateTime? UpdatedOn { get; set; }

        public string? Updatedby { get; set; }
    }

    public class BaseEntity : BaseEntityModel
    {       

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }
    }


}

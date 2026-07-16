using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class LookupConfiguration : IEntityTypeConfiguration<Lookup>
    {
        public void Configure(EntityTypeBuilder<Lookup> entity)
        {
            entity.HasKey(e => e.Id).HasName("lookups_pkey");

            entity.ToTable("lookups", "master");

            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("id");
            entity.Property(e => e.Isdelete).HasDefaultValue(false).HasColumnName("is_delete");
            entity.Property(e => e.Longdescription).HasMaxLength(250).HasColumnName("long_description");
            entity.Property(e => e.Lookupcategory).HasMaxLength(250).HasColumnName("lookup_category");
            entity.Property(e => e.Lookupvalue).HasColumnName("lookup_value");
            entity.Property(e => e.Parentid).HasColumnName("parent_id");
            entity.Property(e => e.Shortdescription).HasMaxLength(100).HasColumnName("short_description");
            entity.Property(e => e.Sortorder).HasColumnName("sortorder"); entity.Property(e => e.Syscode).HasMaxLength(60).HasColumnName("sys_code");
            entity.Property(e => e.UtilityType).HasMaxLength(50).HasColumnName("utility_type");
            entity.Property(e => e.SpecialCode).HasMaxLength(50).HasColumnName("special_code");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

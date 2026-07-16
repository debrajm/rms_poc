using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class UtilityConfiguration : IEntityTypeConfiguration<Utility>
    {
        public void Configure(EntityTypeBuilder<Utility> entity)
        {
            entity.HasKey(e => e.Utilityid).HasName("utility_pkey");

            entity.ToTable("utility", "master");

            entity.Property(e => e.Utilityid).HasColumnName("utility_id");
            entity.Property(e => e.Utilitylongdesc).HasMaxLength(250).HasColumnName("utility_long_desc");
            entity.Property(e => e.Utilityshortdesc).HasMaxLength(50).HasColumnName("utility_short_desc");
            entity.Property(e => e.Utilitysyscode).HasMaxLength(50).HasColumnName("utility_syscode");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

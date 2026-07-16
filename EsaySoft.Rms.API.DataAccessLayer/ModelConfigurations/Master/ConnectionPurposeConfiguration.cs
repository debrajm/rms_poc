using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConnectionPurposeConfiguration : IEntityTypeConfiguration<ConnectionPurpose>
    {
        public void Configure(EntityTypeBuilder<ConnectionPurpose> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_connection_purpose");

            entity.ToTable("connection_purpose", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Code).IsRequired().HasMaxLength(10).HasColumnName("code");
            entity.Property(e => e.ShortDescription).IsRequired().HasMaxLength(100).HasColumnName("short_description");
            entity.Property(e => e.LongDescription).HasMaxLength(250).HasColumnName("long_description");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}
using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> entity)
        {
            entity.HasKey(e => e.RoleId).HasName("rolemaster_pkey");

            entity.ToTable("role", "security");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.HasIndex(entity => entity.RoleId).IsUnique().HasDatabaseName("roleid_userid_ukkey");
            entity.Property(e => e.Code).HasMaxLength(250).HasColumnName("code").IsRequired(true);
            entity.Property(e => e.Description).HasMaxLength(100).HasColumnName("description").IsRequired(true);
            entity.Property(e => e.RoleType).HasColumnName("role_type").IsRequired(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

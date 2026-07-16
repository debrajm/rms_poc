using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class UserModuleConfiguration : IEntityTypeConfiguration<UserModule>
    {
        public void Configure(EntityTypeBuilder<UserModule> entity)
        {
            entity.HasKey(e => e.UserModuleId).HasName("user_moduleid_pkey");

            entity.ToTable("user_module", "security");

            entity.Property(e => e.UserModuleId).UseIdentityAlwaysColumn().HasColumnName("user_module_id");
            entity.HasIndex(entity => entity.UserModuleId).IsUnique().HasDatabaseName("usermoduleid__ukkey");
            entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired(true);
            entity.Property(e => e.ModuleId).HasColumnName("module_id").IsRequired(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.User)
                .WithMany(p => p.UserModules)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("usermodule__user_fk");

            entity.HasOne(d => d.Module)
                .WithMany(p => p.UserModules)
                .HasForeignKey(d => d.ModuleId)
                .HasConstraintName("usermodule__module_fk");

            entity.HasIndex(e => new { e.UserId, e.ModuleId }).IsUnique().HasDatabaseName("usermodule_userid_moduleid_ukkey");
        }
    }
}

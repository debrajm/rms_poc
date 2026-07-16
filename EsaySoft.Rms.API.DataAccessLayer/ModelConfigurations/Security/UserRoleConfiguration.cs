using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> entity)
        {
            entity.HasKey(e => e.UserRoleId).HasName("user_role_pkey");

            entity.ToTable("user_role", "security");

            entity.Property(e => e.UserRoleId).UseIdentityAlwaysColumn().HasColumnName("user_role_id");
            entity.HasIndex(entity => entity.UserRoleId).IsUnique().HasDatabaseName("userrole__ukkey");
            entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired(true);
            entity.Property(e => e.RoleId).HasColumnName("role_id").IsRequired(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.User)
                .WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("userrole__user_fk");

            entity.HasOne(d => d.Role)
                .WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("userrole__role_fk");

            entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique().HasDatabaseName("userrole_userid_roleid_ukkey");
        }
    }
}


using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class UserWiseAdminHierarchyConfiguration : IEntityTypeConfiguration<UserWiseAdminHierarchy>
    {
        public void Configure(EntityTypeBuilder<UserWiseAdminHierarchy> entity)
        {
            entity.HasKey(e => e.UserWiseAdminHierarchyId).HasName("pk_user_wise_admin_hierarchy");

            entity.ToTable("user_wise_admin_hierarchy", "security");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.AdminHierarchyId).HasColumnName("admin_hierarchy_id");
            entity.Property(e => e.EffectiveFrom).HasColumnName("effective_from");
            entity.Property(e => e.EffectiveTo).HasColumnName("effective_to");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Adminhierarchy)
                .WithMany(x => x.UserWiseAdminHierarchies)
                .HasForeignKey(d => d.AdminHierarchyId)
                .HasConstraintName("fk_user_wise_admin_hierarchy_admin_hierarchy");

            entity.HasOne(d => d.User)
                .WithMany(x => x.UserWiseAdminHierarchies)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_user_wise_admin_hierarchy_user");

            entity.HasIndex(e => new { e.UserId, e.AdminHierarchyId })
                .HasDatabaseName("uk_user_admin_hierarchy")
                .IsUnique();
        }
    }
}
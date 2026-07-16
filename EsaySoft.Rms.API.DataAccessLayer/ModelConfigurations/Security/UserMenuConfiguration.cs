using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class UserMenuConfiguration : IEntityTypeConfiguration<UserMenu>
    {
        public void Configure(EntityTypeBuilder<UserMenu> entity)
        {
            entity.HasKey(e => e.UserMenuId).HasName("usermenuid_pkey");

            entity.ToTable("user_menu", "security");

            entity.Property(e => e.UserMenuId).UseIdentityAlwaysColumn().HasColumnName("user_menu_id");
            entity.HasIndex(entity => entity.UserMenuId).IsUnique().HasDatabaseName("usermenuid__ukkey");
            entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired(true);
            entity.Property(e => e.MenuId).HasColumnName("menu_id").IsRequired(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.User)
                .WithMany(p => p.UserMenus)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("usermodule__user_fk");

            entity.HasOne(d => d.Menu)
                .WithMany(p => p.UserMenus)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("usermodule__module_fk");

            entity.HasIndex(e => new { e.UserId, e.MenuId }).IsUnique().HasDatabaseName("usermenu_userid_menuid_ukkey");
        }
    }
}
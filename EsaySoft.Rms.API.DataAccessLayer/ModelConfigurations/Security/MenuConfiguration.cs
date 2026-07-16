using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> entity)
        {
            entity.HasKey(e => e.MenuId).HasName("menuid_pkey");

            entity.ToTable("menu", "security");

            entity.Property(e => e.MenuId).HasColumnName("menu_id");
            entity.HasIndex(entity => entity.MenuId).IsUnique().HasDatabaseName("menuid_ukkey");
            entity.Property(e => e.ModuleId).HasColumnName("module_id");
            entity.Property(e => e.MenuCode).HasMaxLength(50).HasColumnName("menu_code").IsRequired(true);
            entity.Property(e => e.MenuName).HasMaxLength(100).HasColumnName("menu_name").IsRequired(true);
            entity.Property(e => e.IconName).HasColumnName("icon_name").IsRequired(true);
            entity.Property(e => e.MenuRoute).HasMaxLength(200).HasColumnName("menu_route").IsRequired(true);
            entity.Property(e => e.ParentMenuId).HasColumnName("parent_menu_id");
            entity.Property(e => e.OrderNo).HasColumnName("orderno").IsRequired(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Module)
                .WithMany(p => p.Menus)
                .HasForeignKey(d => d.ModuleId)
                .HasConstraintName("menu_moduleid_fkey");
        }
    }
}

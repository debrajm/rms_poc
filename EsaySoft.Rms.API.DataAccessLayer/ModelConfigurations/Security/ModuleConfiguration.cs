using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class ModuleConfiguration : IEntityTypeConfiguration<Module>
    {
        public void Configure(EntityTypeBuilder<Module> entity)
        {
            entity.HasKey(e => e.ModuleId).HasName("moduleid_pkey");

            entity.ToTable("module", "security");

            entity.Property(e => e.ModuleId).HasColumnName("module_id");
            entity.HasIndex(entity => entity.ModuleId).IsUnique().HasDatabaseName("moduleid_ukkey");
            entity.Property(e => e.ModuleCode).HasMaxLength(50).HasColumnName("module_code").IsRequired(true);
            entity.Property(e => e.ModuleName).HasMaxLength(100).HasColumnName("module_name").IsRequired(true);
            entity.Property(e => e.ModuleDesc).HasMaxLength(2000).HasColumnName("module_desc").IsRequired(true);
            entity.Property(e => e.IconName).HasColumnName("icon_name").IsRequired(true);
            entity.Property(e => e.ModuleRoute).HasMaxLength(200).HasColumnName("module_route").IsRequired(true);
            entity.Property(e => e.ParentId).HasColumnName("parent_id");
            entity.Property(e => e.OrderNo).HasColumnName("order_no").IsRequired(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}
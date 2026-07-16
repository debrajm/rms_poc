using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class AdminhierarchyConfiguration : IEntityTypeConfiguration<Adminhierarchy>
    {
        public void Configure(EntityTypeBuilder<Adminhierarchy> entity)
        {
            entity.HasKey(e => e.Adminhierarchyid).HasName("adminhierarchy_pkey");

            entity.ToTable("admin_hierarchy", "master");

            entity.Property(e => e.Adminhierarchyid).UseIdentityAlwaysColumn().HasColumnName("admin_hierarchy_id");
            entity.Property(e => e.Adminhierarchyaddress).HasColumnName("admin_hierarchy_address");
            entity.Property(e => e.Adminhierarchyaltid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("admin_hierarchy_alt_id");
            entity.Property(e => e.AdminhierarchyEmail).HasMaxLength(50).HasColumnName("admin_hierarchy_email");
            entity.Property(e => e.Adminhierarchylongdesc).HasMaxLength(250).HasColumnName("admin_hierarchy_long_desc");
            entity.Property(e => e.Adminhierarchyorderno).HasColumnName("admin_hierarchy_order_no");
            entity.Property(e => e.Adminhierarchyparentid).HasColumnName("admin_hierarchy_parent_id");
            entity.Property(e => e.Adminhierarchyphoneno).HasMaxLength(20).HasColumnName("admin_hierarchy_phone_no");
            entity.Property(e => e.Adminhierarchyshortdesc).HasMaxLength(50).HasColumnName("admin_hierarchy_short_desc");
            entity.Property(e => e.Adminhierarchysyscode).HasMaxLength(50).HasColumnName("admin_hierarchy_syscode");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Hierarchynomenclatureid).HasColumnName("hierarchy_nomenclature_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Hierarchynomenclature).WithMany(p => p.Adminhierarchies)
                .HasForeignKey(d => d.Hierarchynomenclatureid)
                .HasConstraintName("adminhierarchy_hierarchynomenclatureid_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.Adminhierarchies)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("adminhierarchy_serviceid_fkey");
        }
    }
}

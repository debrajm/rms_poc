using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class NetworkAdminhierarchyConfiguration : IEntityTypeConfiguration<NetworkAdminhierarchy>
    {
        public void Configure(EntityTypeBuilder<NetworkAdminhierarchy> entity)
        {
            entity.HasKey(e => e.NetworkAdminhierarchyid).HasName("networkadminhierarchy_pkey");

            entity.ToTable("network_admin_hierarchy", "master");

            entity.Property(e => e.NetworkAdminhierarchyid).UseIdentityAlwaysColumn().HasColumnName("network_admin_hierarchy_id");
            entity.Property(e => e.NetworkAdminhierarchyaltid).HasColumnName("network_admin_hierarchy_alt_id");
            entity.Property(e => e.NetworkAdminhierarchysyscode).HasColumnName("network_admin_hierarchy_sys_code");
            entity.Property(e => e.NetworkAdminhierarchyshortdesc).HasColumnName("network_admin_hierarchy_short_desc");
            entity.Property(e => e.NetworkAdminhierarchylongdesc).HasColumnName("network_admin_hierarchy_long_desc");
            entity.Property(e => e.NetworkAdminhierarchyparentid).HasColumnName("network_admin_hierarchy_parent_id");
            entity.Property(e => e.NetworkAdminhierarchyorderno).HasColumnName("network_admin_hierarchy_order_no");
            entity.Property(e => e.NetworkHierarchyid).HasColumnName("network_hierarchy_id");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.NetworkAdminhierarchyremark).HasColumnName("network_admin_hierarchy_remark");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.NetworkHierarchynomenclature).WithMany(p => p.NetworkAdminhierarchies)
              .HasForeignKey(d => d.NetworkHierarchyid)
              .HasConstraintName("networkadminhierarchy_networkHierarchyid_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.NetworkAdminhierarchies)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("networkadminhierarchy_serviceid_fkey");
        }
    }
}

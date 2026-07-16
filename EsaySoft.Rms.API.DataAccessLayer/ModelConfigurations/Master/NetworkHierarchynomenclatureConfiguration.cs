using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class NetworkHierarchynomenclatureConfiguration : IEntityTypeConfiguration<NetworkHierarchynomenclature>
    {
        public void Configure(EntityTypeBuilder<NetworkHierarchynomenclature> entity)
        {
            entity.HasKey(e => e.Networkhierarchyid).HasName("networkhierarchy_pkey");

            entity.ToTable("network_hierarchy_nomenclature", "master");

            entity.Property(e => e.Networkhierarchyid).UseIdentityAlwaysColumn().HasColumnName("network_hierarchy_id");
            entity.Property(e => e.Networkhierarchyaltid).HasColumnName("network_hierarchy_alt_id");
            entity.Property(e => e.Networkhierarchysyscode).HasColumnName("network_hierarchy_sys_code");
            entity.Property(e => e.Networkhierarchyshortdesc).HasColumnName("network_hierarchy_short_desc");
            entity.Property(e => e.Networkhierarchylongdesc).HasColumnName("network_hierarchy_long_desc");
            entity.Property(e => e.Networkhierarchyparentid).HasColumnName("network_hierarchy_parent_id");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Networkhierarchytype).HasColumnName("network_hierarchy_type");
            entity.Property(e => e.Networkhierarchylookupid).HasColumnName("network_hierarchy_lookup_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Service).WithMany(p => p.NetworkHierarchynomenclatures)
              .HasForeignKey(d => d.Serviceid)
              .HasConstraintName("networkhierarchynomenclature_serviceid_fkey");

        }
    }
}

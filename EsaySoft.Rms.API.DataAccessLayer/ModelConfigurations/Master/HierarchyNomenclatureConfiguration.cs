using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class HierarchyNomenclatureConfiguration : IEntityTypeConfiguration<Hierarchynomenclature>
    {
        public void Configure(EntityTypeBuilder<Hierarchynomenclature> entity)
        {
            entity.HasKey(e => e.Hierarchynomenclatureid).HasName("hierarchynomenclature_pkey");

            entity.ToTable("hierarchy_nomenclature", "master");

            entity.Property(e => e.Hierarchynomenclatureid).UseIdentityAlwaysColumn().HasColumnName("hierarchy_nomenclature_id");
            entity.Property(e => e.Hierarchynomenclaturealtid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("hierarchy_nomenclature_alt_id");
            entity.Property(e => e.Hierarchynomenclaturelongdesc).HasMaxLength(250).HasColumnName("hierarchy_nomenclature_long_desc");
            entity.Property(e => e.Hierarchynomenclatureparentid).HasColumnName("hierarchy_nomenclature_parent_id");
            entity.Property(e => e.Hierarchynomenclatureshortdesc).HasMaxLength(50).HasColumnName("hierarchy_nomenclature_short_desc");
            entity.Property(e => e.Hierarchynomenclaturesyscode).HasMaxLength(50).HasColumnName("hierarchy_nomenclature_sys_code");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Hierarchynomenclaturetype).HasColumnName("hierarchy_nomenclature_type");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.Hierarchynomenclaturelookupid).HasColumnName("hierarchy_nomenclature_lookup_id");

            entity.HasOne(d => d.Service).WithMany(p => p.Hierarchynomenclatures)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("hierarchynomenclature_serviceid_fkey");
        }
    }
}

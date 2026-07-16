using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class RateSlabConfiguration : IEntityTypeConfiguration<Rateslab>
    {
        public void Configure(EntityTypeBuilder<Rateslab> entity)
        {
            entity.HasKey(e => e.Rateslabid).HasName("pk_rateslab");

            entity.ToTable("rate_slab", "master");

            entity.Property(e => e.Rateslabid).UseIdentityAlwaysColumn().HasColumnName("rate_slab_id");
            entity.Property(e => e.Enddate).HasColumnName("end_date");
            entity.Property(e => e.Rateslabaltid).HasColumnName("rate_slab_altid");
            entity.Property(e => e.Rateslablongdesc).HasMaxLength(500).HasColumnName("rate_slab_long_desc");
            entity.Property(e => e.Rateslabshortdesc).HasMaxLength(250).HasColumnName("rate_slab_short_desc");
            entity.Property(e => e.Rateslabsyscode).HasColumnName("rate_slab_sys_code");
            entity.Property(e => e.Rateslabtype).HasMaxLength(50).HasColumnName("rate_slab_type");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Startdate).HasColumnName("start_date");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(entity => entity.Istodapply).HasDefaultValue(false).HasColumnName("is_tod_apply");
            entity.Property(entity => entity.Uomid).HasColumnName("uom_id");
            entity.Property(entity => entity.Rateslabtypeperiodid).HasColumnName("rate_slab_type_periodid");
        }
    }
}

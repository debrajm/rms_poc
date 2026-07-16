using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillingCycleConfiguration : IEntityTypeConfiguration<Billingcycle>
    {
        public void Configure(EntityTypeBuilder<Billingcycle> entity)
        {
            entity.HasKey(e => e.Billingcycleid).HasName("billingcycle_pkey");

            entity.ToTable("billing_cycle", "master");

            entity.Property(e => e.Billingcycleid).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("billing_cycle_id");
            entity.Property(e => e.Billingcyclealtid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("billing_cycle_alt_id");
            entity.Property(e => e.Billingcycleinterval).HasColumnName("billing_cycle_interval");
            entity.Property(e => e.Billingcyclelongdesc).HasColumnName("billing_cycle_long_desc");
            entity.Property(e => e.Billingcycleshortdesc).HasColumnName("billing_cycle_short_desc");
            entity.Property(e => e.Billingcyclesyscode).HasColumnName("billing_cycle_sys_code");
            entity.Property(e => e.Billingcycletimes).HasColumnType("timestamp without time zone").HasColumnName("billing_cycle_times");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");


        }
    }
}

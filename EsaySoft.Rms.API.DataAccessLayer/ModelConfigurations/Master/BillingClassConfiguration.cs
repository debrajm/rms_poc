using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillingClassConfiguration : IEntityTypeConfiguration<BillingClass>
    {
        public void Configure(EntityTypeBuilder<BillingClass> entity)
        {
            entity.HasKey(e => e.Billingclassid).HasName("pk_billingclass");

            entity.ToTable("billing_class", "master");

            entity.Property(e => e.Billingclassid).UseIdentityAlwaysColumn().HasColumnName("billing_class_id");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Billingclassaltid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("billing_class_alt_id");
            entity.Property(e => e.Billingclasslongdesc).HasMaxLength(250).HasColumnName("billing_class_long_desc");
            entity.Property(e => e.Billingclassshortdesc).HasMaxLength(50).HasColumnName("billing_class_short_desc");
            entity.Property(e => e.Billingclasssyscode).HasMaxLength(50).HasColumnName("billing_class_sys_code");
            entity.Property(e => e.Supplytypeid).HasColumnName("supply_type_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Service).WithMany(p => p.BillingClasses)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("billingclass_serviceid_fkey");
        }
    }
}

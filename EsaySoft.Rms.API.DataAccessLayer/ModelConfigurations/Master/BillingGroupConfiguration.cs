using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillingGroupConfiguration : IEntityTypeConfiguration<Billinggroup>
    {
        public void Configure(EntityTypeBuilder<Billinggroup> entity)
        {
            entity.HasKey(e => e.Billinggroupid).HasName("billinggroup_pkey");

            entity.ToTable("billing_group", "master");

            entity.Property(e => e.Billinggroupid).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("billing_group_id");
            entity.Property(e => e.Adminhierarchyaltid).HasColumnName("admin_hierarchy_alt_id");
            entity.Property(e => e.Billinggroupaltid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("billing_group_alt_id");
            entity.Property(e => e.Billinggrouplongdesc).HasColumnName("billing_group_long_desc");
            entity.Property(e => e.Billinggroupshortdesc).HasColumnName("billing_group_short_desc");
            entity.Property(e => e.Billinggroupsyscode).HasColumnName("billing_group_sys_code");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

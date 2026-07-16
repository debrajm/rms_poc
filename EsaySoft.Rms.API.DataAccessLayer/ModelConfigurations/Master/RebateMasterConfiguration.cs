using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class RebateMasterConfiguration : IEntityTypeConfiguration<RebateMaster>
    {
        public void Configure(EntityTypeBuilder<RebateMaster> entity)
        {
            entity.HasKey(e => e.RebateMasterId).HasName("pk_rebatemaster");

            entity.ToTable("rebate_master", "master");

            entity.Property(e => e.RebateMasterId).UseIdentityAlwaysColumn().HasColumnName("rebate_master_id");
            entity.Property(e => e.RebateMasterAltId).HasColumnName("rebate_master_altid");
            entity.Property(e => e.RebateMasterSysCode).HasMaxLength(50).HasColumnName("rebate_master_syscode");
            entity.Property(e => e.RebateMasterShortDesc).HasMaxLength(250).HasColumnName("rebate_master_shortdesc");
            entity.Property(e => e.RebateMasterLongDesc).HasColumnName("rebate_master_longdesc");

            entity.Property(e => e.RebateType).HasColumnName("rebate_type");
            entity.Property(e => e.RebateBasedOn).HasColumnName("rebate_based_on");
            entity.Property(e => e.RebateValueType).HasColumnName("rebate_value_type");
            entity.Property(e => e.RebateCalculationType).HasColumnName("rebate_calculation_type");
            entity.Property(e => e.PaymentMethodType).HasColumnName("payment_method_type");
            entity.Property(e => e.RebateValue).HasColumnName("rebate_value");
            entity.Property(e => e.RebateConditionValue).HasColumnName("rebate_condition_value");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Utilityid).HasColumnName("utility_id");

        }
    }
}

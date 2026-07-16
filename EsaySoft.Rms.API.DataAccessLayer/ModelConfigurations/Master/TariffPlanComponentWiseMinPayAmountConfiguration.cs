using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TariffPlanComponentWiseMinPayAmountConfiguration : IEntityTypeConfiguration<TariffPlanComponentWiseMinPayAmount>
    {
        public void Configure(EntityTypeBuilder<TariffPlanComponentWiseMinPayAmount> entity)
        {
            entity.HasKey(e => e.TariffPlanComponentWiseMinPayAmountId).HasName("pk_tariffplancomponentwiseminpayamount");

            entity.ToTable("tariff_plan_component_wise_min_payamount", "master");

            entity.Property(e => e.TariffPlanComponentWiseMinPayAmountId).UseIdentityAlwaysColumn().HasColumnName("tariff_plan_component_wise_min_payamount_id");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            entity.Property(e => e.TariffComponentId).HasColumnName("tariff_component_id");
            entity.Property(e => e.CalculationType).HasColumnName("calculation_type");
            entity.Property(e => e.Amount).HasColumnName("amount");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.TariffCategory)
                 .WithMany(p => p.TariffPlanComponentWiseMinPayAmounts)
                 .HasForeignKey(d => d.TariffCategoryId)
                 .HasConstraintName("fk_tariffplancomponentwiseminpayamount_tariffcategory");

            entity.HasOne(d => d.TariffComponent)
                    .WithMany(p => p.TariffPlanComponentWiseMinPayAmounts)
                    .HasForeignKey(d => d.TariffComponentId)
                    .HasConstraintName("fk_tariffplancomponentwiseminpayamount_tariffcomponent");

        }
    }
}
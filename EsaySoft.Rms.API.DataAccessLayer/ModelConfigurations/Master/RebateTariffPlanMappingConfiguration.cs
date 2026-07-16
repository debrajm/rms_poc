using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class RebateTariffPlanMappingConfiguration : IEntityTypeConfiguration<RebateTariffPlanMapping>
    {
        public void Configure(EntityTypeBuilder<RebateTariffPlanMapping> entity)
        {
            entity.HasKey(e => e.RebateTariffPlanMappingId).HasName("pk_rebatetariffplanmapping");

            entity.ToTable("rebate_tariff_plan_mapping", "master");

            entity.Property(e => e.RebateTariffPlanMappingId).UseIdentityAlwaysColumn().HasColumnName("rebate_tariff_plan_mapping_id");
            entity.Property(e => e.RebateId).HasColumnName("rebate_id");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            entity.Property(e => e.RebateStartMonthId).HasColumnName("rebate_start_monthid");
            entity.Property(e => e.RebateEndMonthId).HasColumnName("rebate_end_monthid");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Rebate)
                .WithMany(p => p.RebateTariffPlans)
                .HasForeignKey(d => d.RebateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rebatetariffmapping_rebateid");

            entity.HasOne(d => d.RebateStartMonth)
                .WithMany(p => p.RebateTariffPlanFromDateMappings)
                .HasForeignKey(d => d.RebateStartMonthId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rebatetariffmapping_rebatestartmonthid");

            entity.HasOne(d => d.TariffCategory)
                .WithMany(p => p.RebateTariffPlanMappings)
                .HasForeignKey(d => d.TariffCategoryId)
                .HasConstraintName("fk_rebatetariffmapping_tariffcategoryid");

            entity.HasOne(d => d.RebateEndMonth)
                .WithMany(p => p.RebateTariffPlanEndDateMappings)
                .HasForeignKey(d => d.RebateEndMonthId)
                .HasConstraintName("fk_rebatetariffmapping_rebateendmonthid");


            entity.HasIndex(e => new { e.RebateId, e.TariffCategoryId, e.RebateStartMonthId, e.RebateEndMonthId }).IsUnique().HasDatabaseName("ux_rebatetariffplanmapping_rebateid_categoryid");

        }
    }
}
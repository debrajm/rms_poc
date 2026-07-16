using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class RebateTariffMappingConfiguration : IEntityTypeConfiguration<RebateTariffMapping>
    {
        public void Configure(EntityTypeBuilder<RebateTariffMapping> entity)
        {
            entity.HasKey(e => e.RebateTariffMappingId).HasName("pk_rebatetariffmapping");

            entity.ToTable("rebate_tariff_mapping", "master");

            entity.Property(e => e.RebateTariffMappingId).UseIdentityAlwaysColumn().HasColumnName("rebate_tariff_mapping_id");
            entity.Property(e => e.RebateId).HasColumnName("rebate_id");
            entity.Property(e => e.TariffComponentId).HasColumnName("tariff_component_id");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            entity.Property(e => e.RebateStartMonthId).HasColumnName("rebate_start_monthid");
            entity.Property(e => e.RebateEndMonthId).HasColumnName("rebate_end_monthid");
            entity.Property(e => e.TariffCategoryTariffComponentId).HasColumnName("tariff_category_tariff_component_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Rebate)
                .WithMany(p => p.RebateTariffMappings)
                .HasForeignKey(d => d.RebateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rebatetariffmapping_rebateid");

            entity.HasOne(d => d.Tariffcomponent)
                .WithMany(p => p.RebateTariffMappings)
                .HasForeignKey(d => d.TariffComponentId)
                .HasConstraintName("fk_rebatetariffmapping_tariffcomponentid");

            entity.HasOne(d => d.RebateStartMonth)
                .WithMany(p => p.RebateTariffFromDateMappings)
                .HasForeignKey(d => d.RebateStartMonthId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rebatetariffmapping_rebatestartmonthid");

            entity.HasOne(d => d.TariffCategory)
                .WithMany(p => p.RebateTariffMappings)
                .HasForeignKey(d => d.TariffCategoryId)
                .HasConstraintName("fk_rebatetariffmapping_tariffcategoryid");

            entity.HasOne(d => d.RebateEndMonth)
                .WithMany(p => p.RebateTariffToDateMappings)
                .HasForeignKey(d => d.RebateEndMonthId)
                .HasConstraintName("fk_rebatetariffmapping_rebateendmonthid");

            entity.HasOne(d => d.TariffCategoryTariffComponent)
                .WithMany(p => p.RebateTariffMappings)
                .HasForeignKey(d => d.TariffCategoryTariffComponentId)
                .HasConstraintName("fk_rebatetariffmapping_tariffcategorytariffcomponentid");

            entity.HasIndex(e => new { e.RebateId, e.TariffCategoryId, e.TariffComponentId, e.RebateStartMonthId, e.RebateEndMonthId }).IsUnique().HasDatabaseName("ux_rebatetariffmapping_rebateid_categoryid_componentid");
        }
    }
}
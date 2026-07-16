using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class RateSlabDetailConfiguration : IEntityTypeConfiguration<Rateslabdetail>
    {
        public void Configure(EntityTypeBuilder<Rateslabdetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_rateslabdetails");

            entity.ToTable("rate_slab_details", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ComponentId).HasColumnName("component_id");
            entity.Property(e => e.RateSlabId).HasColumnName("rate_slab_id");
            entity.Property(e => e.TariffComponentCategoryRateSlabId).HasColumnName("tariff_component_category_rate_slab_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.MaxUnit).HasPrecision(18, 3).HasColumnName("max_unit");
            entity.Property(e => e.MinUnit).HasPrecision(18, 3).HasColumnName("min_unit");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.UnitPercentage).HasPrecision(8, 3).HasDefaultValueSql("0.00").HasColumnName("unit_percentage");
            entity.Property(e => e.UOMTypeId).HasColumnName("uom_type_id");
            entity.Property(e => e.UnitPrice).HasPrecision(8, 3).HasDefaultValueSql("0.00").HasColumnName("unit_price");
            entity.Property(e => e.ValidationApplied).HasDefaultValue(false).HasColumnName("validation_applied");
            entity.Property(e => e.ValidationRule).HasColumnName("validation_rule");
            entity.Property(e => e.ValidationValue).HasPrecision(8, 3).HasColumnName("validation_value");
            entity.Property(e => e.PercentComponentid).HasColumnName("percent_component_id");
            entity.Property(e => e.CalculationBasis).HasColumnName("calculation_basis");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Rateslab).WithMany(p => p.Rateslabdetails)
                .HasForeignKey(d => d.RateSlabId)
                .HasConstraintName("fk_rateslabdetails_rateslab");

            entity.HasOne(d => d.TariffComponentCategoryRateSlab).WithMany(p => p.Rateslabdetails)
                .HasForeignKey(d => d.TariffComponentCategoryRateSlabId)
                .HasConstraintName("fk_rateslabdetails_tariffcomponentcategoryrateslab");
        }
    }
}

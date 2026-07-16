using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TariffCategoryConfiguration : IEntityTypeConfiguration<Tariffcategory>
    {
        public void Configure(EntityTypeBuilder<Tariffcategory> entity)
        {
            entity.HasKey(e => e.TariffCategoryId).HasName("pk_tariffcategory");

            entity.ToTable("tariff_category", "master");

            entity.Property(e => e.TariffCategoryId).UseIdentityAlwaysColumn().HasColumnName("tariff_category_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.IsPFRuleApplied).HasDefaultValue(false).HasColumnName("is_pfrule_applied");
            entity.Property(e => e.IsSlab).HasColumnName("is_slab");
            entity.Property(e => e.LoadFactorPercentage).HasColumnName("load_factor_percentage");
            entity.Property(e => e.LoadType).HasMaxLength(50).HasColumnName("load_type");
            entity.Property(e => e.PowerFactor).HasPrecision(8, 3).HasColumnName("power_factor");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.SupplyTypeId).HasColumnName("supply_type_id");
            entity.Property(e => e.TariffCategoryLongDesc).HasMaxLength(500).HasColumnName("tariff_category_long_desc");
            entity.Property(e => e.TariffCategoryShortDesc).HasMaxLength(250).HasColumnName("tariff_category_short_desc");
            entity.Property(e => e.TariffCategorySysCode).HasColumnName("tariff_category_syscode");
            entity.Property(e => e.PrepaidPostpaidType).HasColumnName("prepaid_postpaid_type");
            entity.Property(e => e.LedgerId).HasColumnName("ledger_id");
            entity.Property(e => e.Noofdays).HasColumnName("no_ofdays");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.DueDateBasis).HasColumnName("due_date_basis").HasDefaultValue(871);
            entity.Property(e => e.DueDay).HasColumnName("due_day");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

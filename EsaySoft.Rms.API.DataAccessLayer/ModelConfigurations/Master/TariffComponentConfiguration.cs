using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TariffComponentConfiguration : IEntityTypeConfiguration<Tariffcomponent>
    {
        public void Configure(EntityTypeBuilder<Tariffcomponent> entity)
        {
            entity.HasKey(e => e.TariffComponentId).HasName("pk_tariffcomponent");

            entity.ToTable("tariff_component", "master");

            entity.Property(e => e.TariffComponentId).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("tariff_component_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.TariffComponentLongDesc).HasMaxLength(500).HasColumnName("tariff_component_long_desc");
            entity.Property(e => e.TariffComponentShortDesc).HasMaxLength(250).HasColumnName("tariff_component_short_desc");
            entity.Property(e => e.TariffComponentSysCode).HasColumnName("tariff_component_syscode");

            entity.Property(e => e.SubLedgerId).HasColumnName("sub_ledger_id");
            entity.Property(e => e.CategoryTypeId).HasColumnName("category_type").HasDefaultValue(781);
            entity.Property(e => e.IsTODApply).HasDefaultValue(false).HasColumnName("is_tod_apply");
            entity.Property(e => e.IsRequired).HasDefaultValue(false).HasColumnName("is_required");
            entity.Property(e => e.LedgerId).HasColumnName("ledger_id");
            entity.Property(e => e.TODSetupId).HasColumnName("tod_setup_id");
            entity.Property(e => e.UOMId).HasColumnName("uom_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.TODSetup).WithMany(p => p.TariffComponents).HasForeignKey(d => d.TODSetupId).HasConstraintName("fk_tariffcomponent_todsetup");

        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TariffCategoryTariffComponentConfiguration : IEntityTypeConfiguration<Tariffcategorytariffcomponent>
    {
        public void Configure(EntityTypeBuilder<Tariffcategorytariffcomponent> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_tariffcategorytariffcomponent");

            entity.ToTable("tariff_category_tariff_component", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("id");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariff_category_id");
            entity.Property(e => e.Tariffcomponentid).HasColumnName("tariff_component_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.IsRebateApplicable).HasDefaultValue(false).HasColumnName("is_rebate_applicable");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Tariffcategory).WithMany(p => p.Tariffcategorytariffcomponents)
                .HasForeignKey(d => d.Tariffcategoryid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tariffcategorytariffcomponent_tariffcategory");

            entity.HasOne(d => d.Tariffcomponent).WithMany(p => p.Tariffcategorytariffcomponents)
                .HasForeignKey(d => d.Tariffcomponentid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tariffcategorytariffcomponent_tariffcomponent");

            entity.HasIndex(d => new { d.Tariffcategoryid, d.Tariffcomponentid }).IsUnique().HasDatabaseName("ix_tariffcategorytariffcomponent_componentid_categoryid");
        }
    }
}

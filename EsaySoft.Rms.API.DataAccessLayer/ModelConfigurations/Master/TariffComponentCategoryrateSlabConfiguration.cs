using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TariffComponentCategoryRateSlabConfiguration : IEntityTypeConfiguration<Tariffcomponentcategoryrateslab>
    {
        public void Configure(EntityTypeBuilder<Tariffcomponentcategoryrateslab> entity)
        {
            entity.HasKey(e => e.Tariffcomponentcategoryrateslabid).HasName("pk_tariffcomponentcategoryrateslab");

            entity.ToTable("tariff_component_category_rate_slab", "master");

            entity.Property(e => e.Tariffcomponentcategoryrateslabid).UseIdentityAlwaysColumn().HasColumnName("tariff_component_category_rate_slab_id");
            entity.Property(e => e.Rateslabid).HasColumnName("rate_slab_id");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariff_category_id");
            entity.Property(e => e.Tariffcomponentid).HasColumnName("tariff_component_id");
            entity.Property(e => e.TariffCategoryTariffComponentId).HasColumnName("tariff_category_tariff_component_id");   

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Rateslab).WithMany(p => p.Tariffcomponentcategoryrateslabs)
                .HasForeignKey(d => d.Rateslabid)
                .HasConstraintName("fk_tariffcomponentcategoryrateslab_rateslab");

            entity.HasOne(d => d.Tariffcategory).WithMany(p => p.Tariffcomponentcategoryrateslabs)
                .HasForeignKey(d => d.Tariffcategoryid)
                .HasConstraintName("fk_tariffcomponentcategoryrateslab_tariffcategory");

            entity.HasOne(d => d.Tariffcomponent).WithMany(p => p.Tariffcomponentcategoryrateslabs)
                .HasForeignKey(d => d.Tariffcomponentid)
                .HasConstraintName("fk_tariffcomponentcategoryrateslab_tariffcomponent");

            entity.HasOne(d => d.TariffCategoryTariffComponent).WithMany(p => p.Tariffcomponentcategoryrateslabs)
                .HasForeignKey(d => d.TariffCategoryTariffComponentId)
                .HasConstraintName("fk_tariffcomponentcategoryrateslab_tariffcategorytariffcomponent");
        }
    }
}
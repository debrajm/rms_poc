using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerTariffCategorySupplyTypeConfiguration : IEntityTypeConfiguration<Consumertariffcategorysupplytype>
    {
        public void Configure(EntityTypeBuilder<Consumertariffcategorysupplytype> entity)
        {
            entity.HasKey(e => e.Consumertariffcategorysupplytypeid).HasName("consumertariffcompsupplytype_pkey");

            entity.ToTable("consumer_tariff_category_supply_type", "master");

            entity.Property(e => e.Consumertariffcategorysupplytypeid).UseIdentityAlwaysColumn().HasColumnName("consumer_tariff_category_supply_type_id");
            entity.Property(e => e.Consumerid).HasColumnName("consumer_id");
            entity.Property(e => e.Supplytypeid).HasColumnName("supply_type_id");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariff_category_id");
            entity.Property(e => e.Billingclassid).HasColumnName("billing_class_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Supplytype).WithMany(p => p.Consumertariffcategorysupplytypes)
                .HasForeignKey(d => d.Supplytypeid)
                .HasConstraintName("consumertariffcompsupplytype_supplytypeid_fkey");

            entity.HasOne(d => d.Tariffcategory).WithMany(p => p.Consumertariffcategorysupplytypes)
                .HasForeignKey(d => d.Tariffcategoryid)
                .HasConstraintName("consumertariffcompsupplytype_tariffcategoryid_fkey");

            entity.HasOne(d => d.BillingClass).WithMany(p => p.Consumertariffcategorysupplytypes)
                .HasForeignKey(d => d.Billingclassid)
                .HasConstraintName("consumertariffcompsupplytype_billingclassid_fkey");

            entity.HasOne(d => d.Consumer).WithMany(p => p.Consumertariffcategorysupplytypes)
                   .HasForeignKey(d => d.Consumerid)
                   .HasConstraintName("consumertariffcompsupplytype_consumerid_fkey");
        }
    }
}

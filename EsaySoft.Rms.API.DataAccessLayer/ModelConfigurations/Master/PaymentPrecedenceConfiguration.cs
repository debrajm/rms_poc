using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class PaymentPrecedenceConfiguration : IEntityTypeConfiguration<Paymentprecedence>
    {
        public void Configure(EntityTypeBuilder<Paymentprecedence> entity)
        {
            entity.HasKey(e => e.Paymentprecedenceid).HasName("pk_paymentpresidence");

            entity.ToTable("payment_precedence", "master");

            entity.Property(e => e.Paymentprecedenceid).UseIdentityAlwaysColumn().HasColumnName("payment_precedence_id");
            entity.Property(e => e.Precedenceno).HasColumnName("precedence_no");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariff_category_id");
            entity.Property(e => e.Tariffcomponentid).HasColumnName("tariff_component_id");
            entity.Property(e => e.TariffCategoryTariffComponentId).HasColumnName("tariff_category_tariff_component_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Tariffcategory).WithMany(p => p.Paymentprecedences)
                .HasForeignKey(d => d.Tariffcategoryid)
                .HasConstraintName("fk_paymentprecedence_tariffcategory");

            entity.HasOne(d => d.Tariffcomponent).WithMany(p => p.Paymentprecedences)
                .HasForeignKey(d => d.Tariffcomponentid)
                .HasConstraintName("fk_paymentprecedence_tariffcomponent");

           entity.HasOne(d => d.TariffCategoryTariffComponent).WithMany(p => p.Paymentprecedences)
                .HasForeignKey(d => d.TariffCategoryTariffComponentId)
                .HasConstraintName("fk_paymentprecedence_tariffcategorytariffcomponent");

            entity.HasIndex(e => new { e.Tariffcategoryid, e.Tariffcomponentid }).IsUnique().HasDatabaseName("ux_paymentprecedence_tariffcategory_tariffcomponent");
        }
    }
}

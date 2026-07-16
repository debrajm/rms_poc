using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> entity)
        {
            entity.HasKey(e => e.CurrencyId).HasName("currency_pkey");

            entity.ToTable("currency", "master");

            entity.Property(e => e.CurrencyId).UseIdentityAlwaysColumn().HasColumnName("currency_id");
            entity.Property(e => e.CurrencyCountry).HasColumnName("currency_country");
            entity.Property(e => e.CurrencyCode).HasMaxLength(50).HasColumnName("currency_code");
            entity.Property(e => e.CurrencyDescription).HasMaxLength(250).HasColumnName("currency_description");
            entity.Property(e => e.CurrencySymbol).HasColumnName("currency_symbol").HasMaxLength(20);
            entity.Property(e => e.SubCurrencyUnit).HasColumnName("sub_currency_unit").HasMaxLength(50);
            entity.Property(e => e.SubCurrencyUnit).HasColumnName("sub_currency_unit");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}
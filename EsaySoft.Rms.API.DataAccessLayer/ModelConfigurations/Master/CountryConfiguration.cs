using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> entity)
        {
            entity.HasKey(e => e.CountryId).HasName("country_pkey");
            entity.ToTable("country", "master");

            entity.Property(e => e.CountryId).UseIdentityAlwaysColumn().HasColumnName("country_id");
            entity.Property(e => e.CountryName).HasColumnName("country_name");
            entity.Property(e => e.IsoCode).HasColumnName("iso_code");
            entity.Property(e => e.CountryCode).HasColumnName("country_code");
            entity.Property(e => e.PhoneCode).HasColumnName("phone_code");
            entity.Property(e => e.PhoneNoLength).HasColumnName("phone_no_length");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasIndex(e => e.CountryName, "idx_country_name").IsUnique();
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> entity)
        {
            entity.HasKey(e => e.CityId).HasName("city_pkey");
            entity.ToTable("city", "master");

            entity.Property(e => e.CityId).UseIdentityAlwaysColumn().HasColumnName("city_id");
            entity.Property(e => e.CityName).HasColumnName("city_name");
            entity.Property(e => e.CityCode).HasColumnName("city_code");
            entity.Property(e => e.StateId).HasColumnName("state_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.State)
                .WithMany(d => d.Cities)
                .HasForeignKey(e => e.StateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_city_stateid");

            entity.HasIndex(e => new { e.StateId, e.CityCode, e.CityName }, "idx_stateid_cityname").IsUnique();
            entity.HasIndex(e => new { e.CityCode, e.CityName }, "idx_citycode_cityname").IsUnique();

        }
    }
}

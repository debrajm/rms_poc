using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class StreetConfiguration : IEntityTypeConfiguration<Street>
    {
        public void Configure(EntityTypeBuilder<Street> entity)
        {
            entity.HasKey(e => e.StreetId).HasName("street_pkey");
            entity.ToTable("street", "master");

            entity.Property(e => e.StreetId).UseIdentityAlwaysColumn().HasColumnName("street_id");
            entity.Property(e => e.StreetName).HasColumnName("street_name");
            entity.Property(e => e.StreetCode).HasColumnName("street_code");
            entity.Property(e => e.CityId).HasColumnName("city_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.City)
                .WithMany(c => c.Streets)
                .HasForeignKey(e => e.CityId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_street_cityid");

            entity.HasIndex(e => new { e.CityId, e.StreetCode, e.StreetName }, "idx_cityid_streetname").IsUnique();
            entity.HasIndex(e => new { e.StreetCode, e.StreetName }, "idx_streetcode_streetname").IsUnique();
        }
    }
}

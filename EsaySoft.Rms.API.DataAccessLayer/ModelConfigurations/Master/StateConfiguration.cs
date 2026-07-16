using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class StateConfiguration : IEntityTypeConfiguration<State>
    {
        public void Configure(EntityTypeBuilder<State> entity)
        {
            entity.HasKey(e => e.StateId).HasName("state_pkey");
            entity.ToTable("state", "master");

            entity.Property(e => e.StateId).UseIdentityAlwaysColumn().HasColumnName("state_id");
            entity.Property(e => e.StateName).HasColumnName("state_name");
            entity.Property(e => e.StateCode).HasColumnName("state_code");
            entity.Property(e => e.CountyId).HasColumnName("country_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.Country)
                .WithMany(d => d.States)
                .HasForeignKey(e => e.CountyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_state_countryid");

            entity.HasIndex(e => new { e.CountyId, e.StateCode, e.StateName }, "idx_countryid_statename").IsUnique();
            entity.HasIndex(e => new { e.StateCode, e.StateName }, "idx_statecode_statename").IsUnique();
        }
    }
}
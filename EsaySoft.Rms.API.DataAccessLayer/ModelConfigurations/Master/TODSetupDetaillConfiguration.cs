using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TODSetupDetaillConfiguration : IEntityTypeConfiguration<TODSetupDetail>
    {
        public void Configure(EntityTypeBuilder<TODSetupDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_tod_setup_detail");

            entity.ToTable("tod_setup_detail", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.TODSetupId).HasColumnName("tod_setup_id");
            entity.Property(e => e.EffectiveFrom).HasColumnName("effective_from");
            entity.Property(e => e.EffectiveTo).HasColumnName("effective_to");
            entity.Property(e => e.StartTime).HasColumnName("start_time");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.Duration).HasColumnName("duration");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.TODSetup)
                .WithMany(p => p.TODSetupDetails)
                .HasForeignKey(d => d.TODSetupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tod_setup_detail_tod_setup");

            entity.HasIndex(e => new { e.TODSetupId, e.EffectiveFrom, e.EffectiveTo, e.StartTime, e.EndTime }, "uk_tod_setup_detail").IsUnique();
        }
    }
}

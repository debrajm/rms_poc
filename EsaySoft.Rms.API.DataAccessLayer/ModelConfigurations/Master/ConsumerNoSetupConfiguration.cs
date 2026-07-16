using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerNoSetupConfiguration : IEntityTypeConfiguration<ConsumerNoSetup>
    {
        public void Configure(EntityTypeBuilder<ConsumerNoSetup> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_consumerno_setup");

            entity.ToTable("consumerno_setup", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.UtilityId).HasColumnName("utility_id");
            entity.Property(e => e.StartNumber).HasColumnName("start_number");
            entity.Property(e => e.IncrementedBy).HasColumnName("incremented_by");
            entity.Property(e => e.TotalLength).HasColumnName("total_length");
            entity.Property(e => e.IsZeroPadding).HasColumnName("is_zero_padding");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Comapany).WithMany(p => p.ConsumerNoSetups)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_consumerno_setup_company");

            entity.HasOne(d => d.Service).WithMany(p => p.ConsumerNoSetups)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("fk_consumerno_setup_service");

            entity.HasOne(d => d.Utility).WithMany(p => p.ConsumerNoSetups)
                .HasForeignKey(d => d.UtilityId)
                .HasConstraintName("fk_consumerno_setup_utility");

            entity.HasIndex(e => new { e.CompanyId, e.ServiceId, e.UtilityId }, "uk_consumerno_setup_company_service_utility").IsUnique();
        }
    }
}


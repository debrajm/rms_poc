using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerNoSetupDetailConfiguration : IEntityTypeConfiguration<ConsumerNoSetupDetail>
    {
        public void Configure(EntityTypeBuilder<ConsumerNoSetupDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_consumerno_setup_detail");

            entity.ToTable("consumerno_setup_detail", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerNoSetupId).HasColumnName("consumerno_setup_id");
            entity.Property(e => e.FieldTypeId).HasColumnName("field_type_id");
            entity.Property(e => e.FieldLength).HasColumnName("field_length");
            entity.Property(e => e.SequenceNo).HasColumnName("sequence_no");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.ConsumerNoSetup)
                .WithMany(p => p.ConsumerNoSetupDetails)
                .HasForeignKey(d => d.ConsumerNoSetupId)
                .HasConstraintName("fk_consumerno_setup_detail_consumerno_setup");

            entity.HasOne(d => d.FieldType)
                .WithMany(p => p.ConsumerNoSetupDetails)
                .HasForeignKey(d => d.FieldTypeId)
                .HasConstraintName("fk_consumerno_setup_detail_hierarchynomenclature");

            entity.HasIndex(e => new { e.ConsumerNoSetupId, e.FieldTypeId }, "uk_consumerno_setup_detail").IsUnique();
        }
    }
}
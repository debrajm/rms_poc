using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerImportValidationInfoConfiguration : IEntityTypeConfiguration<ConsumerImportValidationInfo>
    {
        public void Configure(EntityTypeBuilder<ConsumerImportValidationInfo> entity)
        {
            entity.HasKey(e => e.ConsumerImportValidationInfoId).HasName("consumerimportvalidationinfo_pkey");

            entity.ToTable("consumer_import_validation_info", "master");

            entity.Property(e => e.ConsumerImportValidationInfoId).HasColumnName("consumer_import_validation_info_id");

            entity.Property(e => e.ConsumerImportDumpId).HasColumnName("consumer_import_dump_id");
            entity.Property(e => e.ValidationType).HasColumnName("validation_type");
            entity.Property(e => e.PropertyName).HasColumnName("property_name");
            entity.Property(e => e.Message).HasColumnName("message");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.ConsumerImportDump)
                .WithMany(p => p.ConsumerImportValidationInfos)
                .HasForeignKey(d => d.ConsumerImportDumpId)
                .HasConstraintName("consumerimportvalidationinfo_consumerimportdumpid_fkey");
        }
    }
}


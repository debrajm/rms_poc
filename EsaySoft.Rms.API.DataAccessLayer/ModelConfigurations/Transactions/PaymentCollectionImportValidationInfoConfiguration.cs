using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class PaymentCollectionImportValidationInfoConfiguration : IEntityTypeConfiguration<PaymentCollectionImportValidationInfo>
    {
        public void Configure(EntityTypeBuilder<PaymentCollectionImportValidationInfo> entity)
        {
            entity.HasKey(e => e.PaymentCollectionImportValidationInfoId).HasName("payment_collection_import_validation_info_id_pkey");

            entity.ToTable("payment_collection_import_validation_info", "trans");

            entity.Property(e => e.PaymentCollectionImportValidationInfoId).HasColumnName("payment_collection_import_validation_info_id");

            entity.Property(e => e.PaymentCollectionImportDumpId).HasColumnName("payment_collection_import_dump_id");
            entity.Property(e => e.ValidationType).HasColumnName("validation_type");
            entity.Property(e => e.PropertyName).HasColumnName("property_name");
            entity.Property(e => e.Message).HasColumnName("message");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.PaymentCollectionImportDump)
                .WithMany(p => p.PaymentCollectionImportValidationInfos)
                .HasForeignKey(d => d.PaymentCollectionImportDumpId)
                .HasConstraintName("payment_collection_import_validation_info_payment_collection_import_validation_info_id_fkey");
        }
    }
}

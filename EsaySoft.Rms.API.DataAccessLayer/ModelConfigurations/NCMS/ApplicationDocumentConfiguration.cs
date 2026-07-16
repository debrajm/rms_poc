using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class ApplicationDocumentConfiguration : IEntityTypeConfiguration<ApplicationDocument>
    {
        public void Configure(EntityTypeBuilder<ApplicationDocument> entity) 
        {
            entity.HasKey(e => e.DocumentId).HasName("pk_applicationdocument");

            entity.ToTable("application_document", "ncms");

            entity.Property(e => e.DocumentId).UseIdentityAlwaysColumn().HasColumnName("document_id");
            entity.Property(e => e.ApplicationId).HasColumnName("application_id");
            
            entity.Property(e => e.DocumentTypeId).HasColumnName("document_type_id");
            entity.Property(e => e.DocumentName).HasColumnName("document_name").HasMaxLength(100);
            entity.Property(e => e.DocumentSize).HasColumnName("document_size");
            entity.Property(e => e.DocumentPath).HasColumnName("document_path");
            entity.Property(e => e.UploadedDate).HasColumnName("uploaded_date");
            entity.Property(e => e.IsPrimaryDocument).HasColumnName("is_primary_document");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.Application)
                .WithMany(d => d.ApplicationDocuments)
                .HasForeignKey(e => e.ApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_applicationdocument_applicationid");

        }
    }
}

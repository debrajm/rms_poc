using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillValidationTypeDetailConfiguration : IEntityTypeConfiguration<BillValidationTypeDetail>
    {
        public void Configure(EntityTypeBuilder<BillValidationTypeDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("billvalidationtypedetail_pkey");

            entity.ToTable("bill_validation_type_detail", "master");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BillValidationTypeId).HasColumnName("bill_validation_type_id").IsRequired(true);
            entity.Property(e => e.ShortCode).HasColumnName("short_code").IsRequired(true);
            entity.Property(e => e.CaptionDescription).HasColumnName("caption_description").IsRequired(true);
            entity.Property(e => e.SequenceNo).HasColumnName("sequence_no").IsRequired(true);
            entity.Property(e => e.ControlType).HasColumnName("control_type").IsRequired(true);
            entity.Property(e => e.DataType).HasColumnName("data_type").IsRequired(true);
            entity.Property(e => e.IsRequired).HasColumnName("is_required").IsRequired(true).HasDefaultValue(false);
            entity.Property(e => e.DataSource).HasColumnName("data_source").IsRequired(false).HasColumnType("jsonb");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.BillValidationType)
                .WithMany(p => p.BillValidationTypeDetails)
                .HasForeignKey(d => d.BillValidationTypeId)
                .HasConstraintName("billvalidationtypedetails_billvalidationtypeid_fkey");
        }
    }
}

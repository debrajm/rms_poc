using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Job
{
    public class UploadedFileDetailConfiguration : IEntityTypeConfiguration<UploadedFileDetail>
    {
        public void Configure(EntityTypeBuilder<UploadedFileDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("uploadedfiledetail_pkey");

            entity.ToTable("uploaded_file_details", "job");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.FileName).HasColumnName("file_name");
            entity.Property(e => e.FilePath).HasColumnName("file_path");
            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.OriginalFileName).HasColumnName("original_filename");
            entity.Property(e => e.FileUtilityType).HasColumnName("file_utility_type");
            entity.Property(e => e.UploadedAt).HasColumnName("uploaded_at");
            entity.Property(e => e.TotalInserted).HasColumnName("total_inserted");
            entity.Property(e => e.TotalRecord).HasColumnName("total_record");
            entity.Property(e => e.Success).HasDefaultValue(false).HasColumnName("success");
            entity.Property(e => e.Messages).HasColumnName("messages");
        }
    }
}

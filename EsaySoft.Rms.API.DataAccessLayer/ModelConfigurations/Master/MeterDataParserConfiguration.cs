using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class MeterDataParserConfiguration : IEntityTypeConfiguration<Meterdataparser>
    {
        public void Configure(EntityTypeBuilder<Meterdataparser> entity)
        {
            entity.HasKey(e => new { e.Parseraltid, e.Parserid }).HasName("meterdataparser_pkey");

            entity.ToTable("meter_data_parser", "job");

            entity.Property(e => e.Parseraltid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("parser_alt_id");
            entity.Property(e => e.Parserid).ValueGeneratedOnAdd().UseIdentityAlwaysColumn().HasColumnName("parser_id");
            entity.Property(e => e.Faileddatastring).HasColumnName("fail_eddata_string");
            entity.Property(e => e.Isparsed).HasDefaultValue(false).HasColumnName("is_parsed");
            entity.Property(e => e.Ispicked).HasDefaultValue(false).HasColumnName("is_picked");
            entity.Property(e => e.Jsondatastring).HasColumnName("json_data_string");
            entity.Property(e => e.Meterphasetype).HasColumnName("meter_phase_type");
            entity.Property(e => e.Parsestatus).HasColumnName("parse_status");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.UtilityType).HasColumnName("utility_type");

            entity.Property(e => e.FileName).HasColumnName("file_name");
            entity.Property(e => e.FilePath).HasColumnName("file_path");
            entity.Property(e => e.FileSize).HasColumnName("file_size");
            entity.Property(e => e.OriginalFileName).HasColumnName("original_filename");
            entity.Property(e => e.UploadedAt).HasColumnName("uploaded_at");
            entity.Property(e => e.TotalInserted).HasColumnName("total_inserted");
            entity.Property(e => e.TotalRecord).HasColumnName("total_record");
            entity.Property(e => e.Messages).HasColumnName("messages");
        }
    }
}

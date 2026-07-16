using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ErrorLogInfoConfiguration : IEntityTypeConfiguration<ErrorLogInfo>
    {
        public void Configure(EntityTypeBuilder<ErrorLogInfo> entity)
        {
            entity.HasKey(e => e.Id).HasName("errorlog_pkey");

            entity.ToTable("error_log_infos", "public");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LogType).HasColumnName("log_type");
            entity.Property(e => e.ApplicationName).HasColumnName("application_name");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.ProcessInfo).HasColumnName("process_info");
            entity.Property(e => e.LogMessage).HasColumnName("log_message");
            entity.Property(e => e.LogTrace).HasColumnName("log_trace");
            entity.Property(e => e.IsArchived).HasColumnName("is_archived").HasDefaultValue(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.PropertyName).HasColumnName("property_name");
        }
    }
}

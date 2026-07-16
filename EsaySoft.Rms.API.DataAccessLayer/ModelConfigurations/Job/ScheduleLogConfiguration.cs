using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Job
{
    public class ScheduleLogConfiguration : IEntityTypeConfiguration<ScheduleLog>
    {
        public void Configure(EntityTypeBuilder<ScheduleLog> entity)
        {
            entity.HasKey(e => e.ScheduleLogId).HasName("schedulelog_pkey");

            entity.ToTable("schedule_log", "job");

            entity.Property(e => e.ScheduleLogId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("schedule_log_id");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.ApiUrl).HasMaxLength(250).HasColumnName("api_url");
            entity.Property(e => e.MethodType).HasMaxLength(20).HasColumnName("method_type");
            entity.Property(e => e.Params)
                .HasColumnName("params")
                .HasColumnType("jsonb"); // Define Params as a JSONB field
            entity.Property(e => e.ResultData)
               .HasColumnName("result_data")
               .HasColumnType("jsonb").IsRequired(false); // Define Params as a JSONB field
            entity.Property(e => e.IsProcessed).HasColumnName("is_processed").HasDefaultValue(false);
            entity.Property(e => e.ExcutionOn).HasColumnName("excution_on");
            entity.Property(e => e.ProcessedOn).HasColumnName("processed_on");
            entity.Property(e => e.IsProcessing).HasColumnName("is_processing").HasDefaultValue(false);
            entity.Property(e => e.IsError).HasColumnName("is_error").HasDefaultValue(false);
            entity.Property(e => e.IsDiscarded).HasColumnName("is_discarded").HasDefaultValue(false);
            entity.Property(e => e.LogMessage).HasColumnName("log_message");
            entity.Property(e => e.Reason).HasColumnName("reason");
            entity.Property(e => e.ErrorLogTrace).HasColumnName("error_log_trace");
            entity.Property(e => e.PostCompleteNotifyParams).HasColumnName("post_complete_notify_params");
            entity.Property(e => e.ParentScheduleLogId).HasColumnName("parent_schedule_log_id");
            entity.Property(e => e.ProcessCraetionDetailId).HasColumnName("process_craetion_detail_id");
            entity.Property(e => e.Priority).HasColumnName("priority");

            entity.HasOne(d => d.Processcreationdetail)
                .WithMany(p => p.ScheduleLogs)
                .HasForeignKey(d => d.ProcessCraetionDetailId)
                .HasConstraintName("schedulelog_processcreationdetailid_fkey");

            entity.HasIndex(e => e.CustomerId, "idx_schedule_log_customer_id");
            entity.HasIndex(e => e.IsProcessed, "idx_schedule_log_is_processed");
        }
    }
}
using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Job
{
    public class ScheduleJobConfiguration : IEntityTypeConfiguration<ScheduleJob>
    {
        public void Configure(EntityTypeBuilder<ScheduleJob> entity)
        {
            entity.HasKey(e => e.JobId).HasName("pk_schedule_job_id");
            entity.ToTable("schedule_job", "job");

            entity.Property(e => e.JobId).UseIdentityAlwaysColumn().HasColumnName("job_id");
            entity.Property(e => e.JobType).HasColumnName("job_type");
            entity.Property(e => e.ParametersJson).HasColumnName("parameters_json");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TotalItems).HasColumnName("total_items");
            entity.Property(e => e.ProcessedItems).HasColumnName("processed_items");
            entity.Property(e => e.ErrorMessage).HasColumnName("error_message");
            entity.Property(e => e.OutputPath).HasColumnName("output_path");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.StartedOn).HasColumnName("started_on");
            entity.Property(e => e.CompletedOn).HasColumnName("completed_on");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Ignore(e => e.Updatedby);
            entity.Ignore(e => e.UpdatedOn);

            entity.HasIndex(e => e.JobType, "idx_schedule_job_type");
            entity.HasIndex(e => e.Status, "idx_schedule_job_status");
        }
    }
}

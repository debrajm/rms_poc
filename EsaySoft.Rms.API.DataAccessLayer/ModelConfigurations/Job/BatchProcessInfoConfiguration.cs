using EsaySoft.Rms.API.DataAccessLayer.Models.Job;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Job
{
    public class BatchProcessInfoConfiguration : IEntityTypeConfiguration<BatchProcessInfo>
    {
        public void Configure(EntityTypeBuilder<BatchProcessInfo> entity)
        {
            entity.HasKey(e => e.Id).HasName("batch_process_info_pkey");
            entity.ToTable("batch_process_info", "job");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.FileName).HasColumnName("file_name");
            entity.Property(e => e.StartTime).HasColumnName("start_time");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.ElapsedTime).HasColumnName("elapsed_time");
            entity.Property(e => e.TotalInserted).HasColumnName("total_inserted");
            entity.Property(e => e.TotalRecord).HasColumnName("total_record");
            entity.Property(e => e.IsSuccess).HasDefaultValue(false).HasColumnName("is_success");
            entity.Property(e => e.Messages).HasColumnName("messages");
            entity.Property(e => e.BillingGroupId).HasColumnName("billing_group_id");
            entity.Property(e => e.YearId).HasColumnName("year_id");
            entity.Property(e => e.MonthId).HasColumnName("month_id");
            entity.Property(e => e.UtilityType).HasColumnName("utility_type");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

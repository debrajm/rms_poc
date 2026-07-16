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
    public class MeterReadingFailedConfiguration : IEntityTypeConfiguration<MeterReadingFailed>
    {
        public void Configure(EntityTypeBuilder<MeterReadingFailed> entity)
        {
            entity.HasKey(e => e.Id).HasName("meter_reading_failed_pkey");
            entity.ToTable("meter_reading_failed", "job");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.MSN).HasColumnName("msn");
            entity.Property(e => e.PayloadJson).HasColumnName("pay_load_json");
            entity.Property(e => e.ErrorMessage).HasColumnName("error_message");
            entity.Property(e => e.JobName).HasColumnName("job_name");
            entity.Property(e => e.BatchNumber).HasColumnName("batch_number");
            entity.Property(e => e.IsProcessed).HasColumnName("is_processed").HasDefaultValue(false);
            entity.Property(e => e.RetryCount).HasColumnName("retry_count");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Ignore(e => e.Updatedby);
            entity.Ignore(e => e.UpdatedOn);
        }
    }
}

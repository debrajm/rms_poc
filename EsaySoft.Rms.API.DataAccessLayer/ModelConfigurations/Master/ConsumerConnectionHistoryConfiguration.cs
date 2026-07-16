using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerConnectionHistoryConfiguration : IEntityTypeConfiguration<ConsumerConnectionHistory>
    {
        public void Configure(EntityTypeBuilder<ConsumerConnectionHistory> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_consumer_connection_history");

            entity.ToTable("consumer_connection_history", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.FromDate).HasColumnName("from_date");
            entity.Property(e => e.ToDate).HasColumnName("to_date");
            entity.Property(e => e.AppliedToDate).HasColumnName("applied_to_date");
            entity.Property(e => e.ConnectionStatusId).HasColumnName("connection_status_id");
            entity.Property(e => e.ServiceRequestNo).HasMaxLength(50).HasColumnName("service_request_no");
            entity.Property(e => e.Remarks).HasMaxLength(500).HasColumnName("remarks");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer).WithMany(p => p.ConsumerConnectionHistories)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("FK_consumer_connection_history_consumer_consumer_id");

            entity.HasIndex(e => e.ConsumerId).HasDatabaseName("IX_consumer_connection_history_consumer_id");
            entity.HasIndex(e => new { e.ConsumerId, e.FromDate, e.ToDate }).HasDatabaseName("IX_consumer_connection_history_fromdate_todate");
        }
    }
}
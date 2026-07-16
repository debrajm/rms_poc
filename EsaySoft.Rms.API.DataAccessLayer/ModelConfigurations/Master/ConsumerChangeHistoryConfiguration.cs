using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerChangeHistoryConfiguration : IEntityTypeConfiguration<ConsumerChangeHistory>
    {
        public void Configure(EntityTypeBuilder<ConsumerChangeHistory> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_consumer_change_history");

            entity.ToTable("consumer_change_history", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.RequestNo).HasMaxLength(50).HasColumnName("request_no");
            entity.Property(e => e.RequestDate).HasColumnName("request_date");
            entity.Property(e => e.PropertyName).IsRequired().HasMaxLength(100).HasColumnName("property_name");
            entity.Property(e => e.OldValue).HasMaxLength(500).HasColumnName("old_value");
            entity.Property(e => e.ChangeValue).HasMaxLength(500).HasColumnName("change_value");
            entity.Property(e => e.ChangedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("changed_on");
            entity.Property(e => e.ChangedBy).IsRequired().HasMaxLength(100).HasColumnName("changed_by");
            entity.Property(e => e.Remarks).HasMaxLength(500).HasColumnName("remarks");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer).WithMany(p => p.ConsumerChangeHistories)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("FK_consumer_change_history_consumer_consumer_id");

            entity.HasIndex(e => e.ConsumerId).HasDatabaseName("IX_consumer_change_history_consumer_id");
            entity.HasIndex(e => new { e.ConsumerId, e.ChangedOn }).HasDatabaseName("IX_consumer_change_history_consumer_property_changedon");

        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class RebateConsumerMappingConfiguration : IEntityTypeConfiguration<RebateConsumerMapping>
    {
        public void Configure(EntityTypeBuilder<RebateConsumerMapping> entity)
        {
            entity.HasKey(e => e.RebateConsumerMappingId).HasName("pk_rebateconsumermapping");

            entity.ToTable("rebate_consumer_mapping", "master");

            entity.Property(e => e.RebateConsumerMappingId).UseIdentityAlwaysColumn().HasColumnName("rebate_consumer_mapping_id");
            entity.Property(e => e.RebateId).HasColumnName("rebate_id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.RebateStartMonthId).HasColumnName("rebate_startmonth_id");
            entity.Property(e => e.RebateEndMonthId).HasColumnName("rebate_endmonth_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Rebate)
                .WithMany(p => p.RebateConsumerMappings)
                .HasForeignKey(d => d.RebateId)
                .HasConstraintName("fk_rebateconsumermapping_rebateid");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.RebateConsumerMappings)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("fk_rebateconsumermapping_consumerid");

            entity.HasOne(d => d.RebateStartMonth)
                .WithMany(p => p.RebateConsumerMappings)
                .HasForeignKey(d => d.RebateStartMonthId)
                .HasConstraintName("fk_rebateconsumermapping_rebatestartmonthid");

            entity.HasIndex(e => new { e.ConsumerId, e.RebateId }).IsUnique().HasDatabaseName("ux_rebateconsumermapping_consumerid_rebateid");
        }
    }
}
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class LocationWiseProcessSummaryConfiguration : IEntityTypeConfiguration<LocationWiseProcessSummary>
    {
        public void Configure(EntityTypeBuilder<LocationWiseProcessSummary> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_location_wise_process_summary");

            entity.ToTable("location_wise_process_summary", "trans");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.AdminHierarchyId).HasColumnName("admin_hierarchy_id");
            entity.Property(e => e.FinyearId).HasColumnName("finyear_id");
            entity.Property(e => e.FinyearDetailId).HasColumnName("finyear_detail_id");
            entity.Property(e => e.BillingGroupId).HasColumnName("billing_group_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.TariffId).HasColumnName("tariff_id");
            entity.Property(e => e.ActiveConsumerCount).HasColumnName("active_consumer_count");
            entity.Property(e => e.TempDisconnectConsumerCount).HasColumnName("temp_disconnect_consumer_count");
            entity.Property(e => e.PermDisconnetConsumerCount).HasColumnName("perm_disconnet_consumer_count");
            entity.Property(e => e.TotalReadingReceiveCount).HasColumnName("total_reading_receive_count");
            entity.Property(e => e.TotalValidReadingCount).HasColumnName("total_valid_reading_count");
            entity.Property(e => e.TotalInValidReadingCount).HasColumnName("total_in_valid_reading_count");
            entity.Property(e => e.TotalConsumerUnit).HasColumnName("total_consumer_unit");
            entity.Property(e => e.TotalBilledConsumerCount).HasColumnName("total_billed_consumer_count");
            entity.Property(e => e.TotalValidBillConsumerCount).HasColumnName("total_valid_bill_consumer_count");
            entity.Property(e => e.TotalInvalidBillConsumerCount).HasColumnName("total_invalid_bill_consumer_count");
            entity.Property(e => e.TotalUnBilledCounsumerCount).HasColumnName("total_un_billed_counsumer_count");
            entity.Property(e => e.TotalBilledAmount).HasColumnType("numeric(18,3)").HasColumnName("total_billed_amount");
            entity.Property(e => e.FullPaidConsumerCount).HasColumnName("full_paid_consumer_count");
            entity.Property(e => e.PartialPaidConsumerCount).HasColumnName("partial_paid_consumer_count");
            entity.Property(e => e.TotalReceiveAmount).HasColumnType("numeric(18,3)").HasColumnName("total_receive_amount");
            entity.Property(e => e.DefaulterCount).HasColumnName("defaulter_count");
            entity.Property(e => e.TotalDefaulterAmount).HasColumnType("numeric(18,3)").HasColumnName("total_defaulter_amount");
            entity.Property(e => e.Status).HasMaxLength(20).HasColumnName("status");
            entity.Property(e => e.LastProcessedOn).HasColumnName("last_processed_on");


            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.AdminHierarchy)
                .WithMany(p => p.LocationWiseProcessSummaries)
                .HasForeignKey(d => d.AdminHierarchyId)
                .HasConstraintName("fk_consumer_process_summary_admin_hierarchy_id");

            entity.HasOne(d => d.Finyear)
                .WithMany(p => p.LocationWiseProcessSummaries)
                .HasForeignKey(d => d.FinyearId)
                .HasConstraintName("fk_consumer_process_summary_finyear_id");

            entity.HasOne(d => d.FinyearDetail)
                .WithMany(p => p.LocationWiseProcessSummaries)
                .HasForeignKey(d => d.FinyearDetailId)
                .HasConstraintName("fk_consumer_process_summary_finyear_detail_id");

            entity.HasOne(d => d.BillingGroup)
                .WithMany(p => p.LocationWiseProcessSummaries)
                .HasForeignKey(d => d.BillingGroupId)
                .HasConstraintName("fk_consumer_process_summary_billing_group_id");

            entity.HasOne(d => d.Tariff)
                .WithMany(p => p.LocationWiseProcessSummaries)
                .HasForeignKey(d => d.TariffId)
                .HasConstraintName("fk_location_wise_process_summary_tariff_id");

            entity.HasIndex(e => new { e.AdminHierarchyId, e.FinyearId, e.FinyearDetailId, e.BillingGroupId, e.CategoryId, e.TariffId }, "uk_locwise_process_summary_admin_hierarchy_id_finyear_id_finyear_detail_id").IsUnique();
        }
    }
}
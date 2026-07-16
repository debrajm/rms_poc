using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class ConsumerBillingSummaryConfiguration : IEntityTypeConfiguration<ConsumerBillingSummary>
    {
        public void Configure(EntityTypeBuilder<ConsumerBillingSummary> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_consumer_billing_summary");

            entity.ToTable("consumer_billing_summary", "trans");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.LastMeterReading).HasColumnType("numeric(18, 3)").HasColumnName("last_meter_reading");
            entity.Property(e => e.LastMeterReadingDate).HasColumnName("last_meter_reading_date");
            entity.Property(e => e.LastConsumeUnit).HasColumnType("numeric(18, 3)").HasColumnName("last_consume_unit");
            entity.Property(e => e.AverageReading).HasColumnType("numeric(18, 3)").HasColumnName("average_reading");
            entity.Property(e => e.BillingHeaderId).HasColumnName("billing_header_id");
            entity.Property(e => e.LastBillNo).HasMaxLength(50).HasColumnName("last_bill_no");
            entity.Property(e => e.LastBillAmount).HasColumnType("numeric(18, 3)").HasColumnName("last_bill_amount");
            entity.Property(e => e.PaymentCollectionDetailId).HasColumnName("payment_collection_detail_id");
            entity.Property(e => e.LastPaidAmount).HasColumnType("numeric(18, 3)").HasColumnName("last_paid_amount");
            entity.Property(e => e.LastPaymentDate).HasColumnName("last_payment_date");
            entity.Property(e => e.DueAmount).HasColumnType("numeric(18, 3)").HasColumnName("due_amount");
            entity.Property(e => e.AdvanceAmount).HasColumnType("numeric(18, 3)").HasColumnName("advance_amount");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.BillingHeader).WithMany(p => p.ConsumerBillingSummaries).HasForeignKey(d => d.BillingHeaderId).HasConstraintName("fk_consumer_billing_summary_billing_header_id");
            entity.HasOne(d => d.Consumer).WithMany(p => p.ConsumerBillingSummaries).HasForeignKey(d => d.ConsumerId).HasConstraintName("fk_consumer_billing_summary_consumer_id");
            entity.HasOne(d => d.PaymentcollectionDetail).WithMany(p => p.ConsumerBillingSummaries).HasForeignKey(d => d.PaymentCollectionDetailId).HasConstraintName("fk_consumer_billing_summary_payment_collection_detail_id");

            entity.HasIndex(e => e.ConsumerId, "ix_consumer_billing_summary_consumer_id").IsUnique();
        }
    }
}
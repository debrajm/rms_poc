using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class ConsumerAdvanceDetailConfiguration : IEntityTypeConfiguration<ConsumerAdvanceDetail>
    {
        public void Configure(EntityTypeBuilder<ConsumerAdvanceDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_consumer_advance_detail");

            entity.ToTable("consumer_advance_detail", "trans");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.FinyearId).HasColumnName("finyear_id");
            entity.Property(e => e.FinyearDetailId).HasColumnName("finyear_detail_id");
            entity.Property(e => e.PaymentCollectionDetailId).HasColumnName("payment_collection_detail_id");
            entity.Property(e => e.PaymentDate).HasColumnType("date").HasColumnName("payment_date");
            entity.Property(e => e.ReceiptNo).HasMaxLength(50).HasColumnName("receipt_no");
            entity.Property(e => e.PaidAmount).HasColumnType("numeric(18, 3)").HasColumnName("paid_amount");
            entity.Property(e => e.PaymentMode).HasMaxLength(20).HasColumnName("paymentmode");
            entity.Property(e => e.ChequeNo).HasMaxLength(20).HasColumnName("cheque_no");
            entity.Property(e => e.ChequeDate).HasColumnType("date").HasColumnName("cheque_date");
            entity.Property(e => e.DraweeBank).HasMaxLength(100).HasColumnName("drawee_bank");
            entity.Property(e => e.IFSCCode).HasMaxLength(20).HasColumnName("ifsc_code");
            entity.Property(e => e.TrasactionNo).HasMaxLength(50).HasColumnName("transaction_no");
            entity.Property(e => e.TrasactionDate).HasColumnType("date").HasColumnName("transaction_date");
            entity.Property(e => e.IsCanceled).HasColumnName("is_canceled");
            entity.Property(e => e.CancelReasonId).HasColumnName("cancel_reason_id");
            entity.Property(e => e.CancelReason).HasMaxLength(200).HasColumnName("cancel_reason");
            entity.Property(e => e.CancelOtherReason).HasMaxLength(200).HasColumnName("cancel_other_reason");
            entity.Property(e => e.IsCleared).HasColumnName("is_cleared");
            entity.Property(e => e.ClearedOn).HasColumnType("date").HasColumnName("cleared_on");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.Consumer).WithMany(p => p.ConsumerAdvanceDetails).HasForeignKey(d => d.ConsumerId).HasConstraintName("fk_consumer_advance_detail_consumer_id");
            entity.HasOne(e => e.Finyear).WithMany(p => p.ConsumerAdvanceDetails).HasForeignKey(d => d.FinyearId).HasConstraintName("fk_consumer_advance_detail_finyear_id");
            entity.HasOne(e => e.FinyearDetail).WithMany(p => p.ConsumerAdvanceDetails).HasForeignKey(d => d.FinyearDetailId).HasConstraintName("fk_consumer_advance_finyear_detail_id");
            entity.HasOne(e => e.PaymentCollectionDetail).WithMany(p => p.ConsumerAdvanceDetails).HasForeignKey(d => d.PaymentCollectionDetailId).HasConstraintName("fk_consumer_advance_payment_collection_detail_id");

            entity.HasIndex(e => e.ConsumerId, "ix_consumer_billing_summary_consumer_id");
            entity.HasIndex(e => new { e.ConsumerId, e.FinyearId, e.FinyearDetailId }).HasDatabaseName("ux_consumer_advance_consumer_id_finyearid_detail_id");
        }
    }
}
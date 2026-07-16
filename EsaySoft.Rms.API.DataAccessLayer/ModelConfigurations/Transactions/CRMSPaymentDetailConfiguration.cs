using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class CRMSPaymentDetailConfiguration : IEntityTypeConfiguration<CRMSPaymentDetail>
    {
        public void Configure(EntityTypeBuilder<CRMSPaymentDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_crms_payment_detail_id");

            entity.ToTable("crms_payment_detail", "trans");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");

            entity.Property(e => e.CRMSPaymentInfoId).HasColumnName("crms_payment_info_id");
            entity.Property(e => e.Paymentcollectionmonth).HasColumnName("payment_collection_month");
            entity.Property(e => e.PaymentCollectionyear).HasColumnName("payment_collection_year");
            entity.Property(e => e.PaymentMode).HasColumnName("payment_mode");
            entity.Property(e => e.PaymentCollectionDate).HasColumnName("payment_collection_date");
            entity.Property(e => e.PayableAmount).HasPrecision(18, 3).HasColumnName("payable_amount");
            entity.Property(e => e.PaidAmount).HasPrecision(18, 3).HasColumnName("paid_amount");
            entity.Property(e => e.DueAmount).HasPrecision(18, 3).HasColumnName("due_amount");
            entity.Property(e => e.PaymentCollectionStatus).HasColumnName("payment_collection_status");
            entity.Property(e => e.ChequeNo).HasColumnName("cheque_no");
            entity.Property(e => e.ChequeDate).HasColumnName("cheque_date");
            entity.Property(e => e.DraweeBank).HasColumnName("drawee_bank");
            entity.Property(e => e.TrasactionNo).HasColumnName("transaction_no");
            entity.Property(e => e.TrasactionDate).HasColumnName("transaction_date");
            entity.Property(e => e.FinyearId).HasColumnName("fin_year_id");
            entity.Property(e => e.FinyearDetailId).HasColumnName("fin_year_detail_id");
            entity.Property(e => e.PaymentReceiptNo).HasColumnName("payment_receipt_no");
            entity.Property(e => e.CancelReason).HasColumnName("cancel_reason");
            entity.Property(e => e.CancelOtherReason).HasColumnName("cancel_other_reason");
            entity.Property(e => e.CancelReasonId).HasColumnName("cancel_reason_id");
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.HasOne(d => d.CRMSPaymentInfo)
                .WithMany(p => p.CRMSPaymentDetails)
                .HasForeignKey(d => d.CRMSPaymentInfoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_crms_payment_detail_crms_payment_info");

        }
    }
}

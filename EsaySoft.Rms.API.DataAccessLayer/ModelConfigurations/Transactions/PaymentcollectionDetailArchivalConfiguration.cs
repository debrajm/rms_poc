using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class PaymentcollectionDetailArchivalConfiguration : IEntityTypeConfiguration<PaymentcollectionDetailArchival>
    {
        public void Configure(EntityTypeBuilder<PaymentcollectionDetailArchival> entity)
        {
            entity.HasKey(e => e.Id).HasName("paymentcollectiondetailarchival_pkey");

            entity.ToTable("payment_collection_detail_archival", "trans");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");

            entity.Property(e => e.Paymentcollectiondetailid).HasColumnName("payment_collection_detail_id");
            entity.Property(e => e.Paymentcollectionid).HasColumnName("payment_collection_id");

            entity.Property(e => e.Billrefid).HasColumnName("bill_refid");
            entity.Property(e => e.Chequedate).HasColumnName("cheque_date");
            entity.Property(e => e.Chequeno).HasColumnType("character varying").HasColumnName("cheque_no");
            entity.Property(e => e.Consumerid).HasColumnName("consumer_id");
            entity.Property(e => e.Draweebank).HasColumnType("character varying").HasColumnName("drawee_bank");
            entity.Property(e => e.Dueamount).HasPrecision(12, 3).HasColumnName("due_amount");
            entity.Property(e => e.Paidamount).HasPrecision(12, 3).HasColumnName("paid_amount");
            entity.Property(e => e.Payableamount).HasPrecision(12, 3).HasColumnName("payable_amount");
            entity.Property(e => e.Paymentcollectiondate).HasColumnName("payment_collection_date");
            entity.Property(e => e.Paymentcollectionmonth).HasColumnName("payment_collectio_nmonth");
            entity.Property(e => e.Paymentcollectionstatus).HasColumnType("character varying").HasColumnName("payment_collection_status");
            entity.Property(e => e.Paymentcollectionyear).HasColumnName("payment_collection_year");
            entity.Property(e => e.Paymentmode).HasColumnType("character varying").HasColumnName("payment_mode");
            entity.Property(e => e.Trasactiondate).HasColumnName("trasaction_date");
            entity.Property(e => e.Trasactionno).HasColumnType("character varying").HasColumnName("trasaction_no");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.Property(e => e.PaymentReceiptNo).HasColumnName("payment_receipt_no");
            entity.Property(e => e.Finyearid).HasColumnName("finyear_id");
            entity.Property(e => e.Finyeardetailid).HasColumnName("finyear_detail_id");
            entity.Property(e => e.CancelReason).HasColumnName("cancel_reason");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.CancelReasonId).HasColumnName("cancel_reason_id");
            entity.Property(e => e.CancelOtherReason).HasColumnName("cancel_other_reason");
        }
    }
}

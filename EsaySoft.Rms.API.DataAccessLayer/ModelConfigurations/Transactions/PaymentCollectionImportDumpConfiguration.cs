using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class PaymentCollectionImportDumpConfiguration : IEntityTypeConfiguration<PaymentCollectionImportDump>
    {
        public void Configure(EntityTypeBuilder<PaymentCollectionImportDump> entity)
        {
            entity.HasKey(e => e.Id).HasName("payment_collection_import_dump_pkey");

            entity.ToTable("payment_collection_import_dump", "trans");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.BillNo).HasColumnName("bill_no");
            entity.Property(e => e.BillDate).HasColumnName("bill_date");
            entity.Property(e => e.PaymentCollectionDate).HasColumnName("payment_collection_date");
            entity.Property(e => e.PaymentMode).HasColumnName("payment_mode");
            entity.Property(e => e.ReceiptNo).HasColumnName("receipt_no");
            entity.Property(e => e.PayableAmount).HasColumnName("payable_amount");
            entity.Property(e => e.PaidAmount).HasColumnName("paid_amount");
            entity.Property(e => e.TransactionRefNo).HasColumnName("transaction_ref_no");
            entity.Property(e => e.TransactionDate).HasColumnName("transaction_date");
            entity.Property(e => e.ChequeNo).HasColumnName("cheque_no");
            entity.Property(e => e.ChequeDate).HasColumnName("cheque_date");
            entity.Property(e => e.IFSCCode).HasColumnName("ifsc_code");
            entity.Property(e => e.Gateway).HasColumnName("gateway");
            entity.Property(e => e.DivisionCode).HasColumnName("division_code");
            entity.Property(e => e.SubDivisionCode).HasColumnName("sub_division_code");
            entity.Property(e => e.BillingGroup).HasColumnName("billing_group");
            entity.Property(e => e.UtilityType).HasColumnName("utility_type");
            entity.Property(e => e.Isvalidate).HasColumnName("is_validate");
            entity.Property(e => e.Isapprove).HasColumnName("is_approve");
            entity.Property(e => e.Isprocess).HasColumnName("is_process");
            entity.Property(e => e.ValidationMessage).HasColumnType("jsonb").HasColumnName("validation_message");

        }
    }
}

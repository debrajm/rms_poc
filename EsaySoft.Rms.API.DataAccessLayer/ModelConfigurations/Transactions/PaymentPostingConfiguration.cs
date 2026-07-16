using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class PaymentPostingConfiguration : IEntityTypeConfiguration<PaymentPosting>
    {
        public void Configure(EntityTypeBuilder<PaymentPosting> entity)
        {
            entity.HasKey(e => e.PaymentPostingId).HasName("paymentposting_pkey");

            entity.ToTable("payment_posting", "trans");

            entity.Property(e => e.PaymentPostingId).UseIdentityAlwaysColumn().HasColumnName("payment_posting_id");

            entity.Property(e => e.Finyr).HasMaxLength(100).HasColumnName("fin_yr");
            entity.Property(e => e.VoucherNo).HasMaxLength(100).HasColumnName("voucher_no");
            entity.Property(e => e.VoucherDate).HasColumnName("voucher_date");
            entity.Property(e => e.PrefixType).HasMaxLength(100).HasColumnName("prefix_type");
            entity.Property(e => e.BillingMonth).HasColumnName("billing_month");
            entity.Property(e => e.BillingYear).HasColumnName("billing_year");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.SubDivisionId).HasColumnName("sub_division_id");
            entity.Property(e => e.BillingGroupId).HasColumnName("billing_group_id");
            entity.Property(e => e.PaymentCollectionId).HasColumnName("payment_collection_id");
            entity.Property(e => e.DrAmount).HasColumnName("dr_amount");
            entity.Property(e => e.CrAmount).HasColumnName("cr_amount");
            entity.Property(e => e.TransactionType).HasMaxLength(20).HasColumnName("transaction_type");
            entity.Property(e => e.Narration).HasMaxLength(1000).HasColumnName("narration");
            entity.Property(e => e.RefVoucherNo).HasMaxLength(100).HasColumnName("ref_voucher_no");
            entity.Property(e => e.RefAccountPostingId).HasColumnName("ref_account_posting_id");
            entity.Property(e => e.IsReveralEntry).HasColumnName("is_reveral_entry");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.DeleteReason).HasMaxLength(1000).HasColumnName("delete_reason");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.PaymentPostings)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("paymentposting_consumerid_fkey");

            entity.HasOne(d => d.BillingGroup)
                .WithMany(p => p.PaymentPostings)
                .HasForeignKey(d => d.BillingGroupId)
                .HasConstraintName("paymentposting_billinggroupid_fkey");

            entity.HasOne(d => d.PaymentCollection)
                .WithMany(p => p.PaymentPostings)
                .HasForeignKey(d => d.PaymentCollectionId)
                .HasConstraintName("paymentposting_paymentcollectionid_fkey");
        }
    }
}


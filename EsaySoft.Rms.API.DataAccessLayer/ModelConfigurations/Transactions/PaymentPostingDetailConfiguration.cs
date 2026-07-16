using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class PaymentPostingDetailConfiguration : IEntityTypeConfiguration<PaymentPostingDetail>
    {
        public void Configure(EntityTypeBuilder<PaymentPostingDetail> entity)
        {
            entity.HasKey(e => e.PaymentPostingDetailId).HasName("paymentpostingdetail_pkey");

            entity.ToTable("payment_posting_detail", "trans");

            entity.Property(e => e.PaymentPostingDetailId).UseIdentityAlwaysColumn().HasColumnName("payment_posting_detail_id");

            entity.Property(e => e.PaymentPostingId).HasColumnName("payment_posting_id");
            entity.Property(e => e.SerialNo).HasColumnName("serial_no");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            entity.Property(e => e.TariffComponentId).HasColumnName("tariff_component_id");
            entity.Property(e => e.LedgerId).HasColumnName("ledger_id");
            entity.Property(e => e.ParentLedgerId).HasColumnName("parent_ledger_id");
            entity.Property(e => e.AmtCr).HasColumnName("amt_cr");
            entity.Property(e => e.AmtDr).HasColumnName("amt_dr");
            entity.Property(e => e.Narration).HasColumnName("narration");
            entity.Property(e => e.RefPaymentPostingSerialNo).HasColumnName("ref_payment_posting_serialno");
            entity.Property(e => e.RefPaymentPostingDetailId).HasColumnName("ref_payment_posting_detail_id");


            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.PaymentPosting)
                .WithMany(p => p.PaymentPostingDetaiils)
                .HasForeignKey(d => d.PaymentPostingId)
                .HasConstraintName("paymentpostingdetail_paymentpostingid_fkey");

            entity.HasOne(d => d.TariffCategory)
                .WithMany(p => p.PaymentPostingDetaiils)
                .HasForeignKey(d => d.TariffCategoryId)
                .HasConstraintName("paymentpostingdetail_tariffcategoryid_fkey");

            entity.HasOne(d => d.TariffComponent)
                .WithMany(p => p.PaymentPostingDetaiils)
                .HasForeignKey(d => d.TariffComponentId)
                .HasConstraintName("paymentpostingdetail_tariffcomponentid_fkey");

        }
    }
}
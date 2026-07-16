using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class BillingHeaderConfiguration : IEntityTypeConfiguration<BillingHeader>
    {
        public void Configure(EntityTypeBuilder<BillingHeader> entity)
        {
            entity.HasKey(e => e.BillingHeaderId).HasName("pk_billing_header_id");

            entity.ToTable("billing_header", "trans");

            entity.Property(e => e.BillingHeaderId)
                .UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.BillNo).HasColumnName("bill_no");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            entity.Property(e => e.DivisionId).HasColumnName("division_id");
            entity.Property(e => e.SubDivisionId).HasColumnName("sub_division_id");
            entity.Property(e => e.AdminHierarchyId).HasColumnName("admin_hierarchy_id");
            entity.Property(e => e.BillingGroupId).HasColumnName("billing_group_id");
            entity.Property(e => e.FinyearId).HasColumnName("finyear_id");
            entity.Property(e => e.FinyearDetailId).HasColumnName("finyear_detail_id");
            entity.Property(e => e.TotalConsumtionUnit).HasPrecision(18, 3).HasColumnName("total_consumtion_unit");
            entity.Property(e => e.UnitCharges).HasPrecision(18, 3).HasColumnName("unit_charges");
            entity.Property(e => e.TotalBillAmount).HasPrecision(18, 3).HasColumnName("total_bill_amount");
            entity.Property(e => e.TotalRebateAmount).HasPrecision(18, 3).HasColumnName("total_rebate_amount");
            entity.Property(e => e.TotalSubsidyAmount).HasPrecision(18, 3).HasColumnName("total_subsidy_amount");
            entity.Property(e => e.TotalTaxAmount).HasPrecision(18, 3).HasColumnName("total_tax_amount");
            entity.Property(e => e.ArrearAmount).HasPrecision(18, 3).HasColumnName("arrear_amount");
            entity.Property(e => e.TotalPayableAmount).HasPrecision(18, 3).HasColumnName("total_payable_amount");
            entity.Property(e => e.BillStatus).HasMaxLength(50).HasColumnName("bill_status");
            entity.Property(e => e.YearMonth).HasColumnName("year_month");
            entity.Property(e => e.BillDate).HasColumnName("bill_date").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.BillDueDate).HasColumnName("bill_due_date").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsCancel).HasDefaultValueSql("false").HasColumnName("is_cancel");
            entity.Property(e => e.CancelReason).HasColumnName("cancel_reason");
            entity.Property(e => e.CancelOtherReason).HasColumnName("cancel_other_reason");
            entity.Property(e => e.CancelReasonId).HasColumnName("cancel_reason_id");
            entity.Property(e => e.BillBasis).HasColumnName("bill_basis");
            entity.Property(e => e.BulkPrintDate).HasColumnName("bulk_print_date");
            entity.Property(e => e.IndividualPrintDate).HasColumnName("individual_print_date");
            entity.Property(e => e.IsLocked).HasDefaultValueSql("false").HasColumnName("is_locked");
            entity.Property(e => e.CurrentDueAmount).HasPrecision(18, 3).HasColumnName("current_due_amount");
            entity.Property(e => e.BillCancellationDate).HasColumnName("bill_cancellation_date");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.ReceiptFileName).HasColumnName("receipt_file_name");
            entity.Property(e => e.ReceiptFilePath).HasColumnName("receipt_file_path");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.BillingHeaders)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("billing_header_consumerid_fkey");

            entity.HasOne(d => d.TariffCategory)
                .WithMany(p => p.BillingHeaders)
                .HasForeignKey(d => d.TariffCategoryId)
                .HasConstraintName("billing_header_tariffcategoryid_fkey");

            entity.HasOne(d => d.BillingGroup)
                .WithMany(p => p.BillingHeaders)
                .HasForeignKey(d => d.BillingGroupId)
                .HasConstraintName("billing_header_billinggroupid_fkey");

            entity.HasOne(d => d.FinancialYear)
                .WithMany(p => p.BillingHeaders)
                .HasForeignKey(d => d.FinyearId)
                .HasConstraintName("billing_header_finyearid_fkey");

            entity.HasOne(d => d.FinancialYearDetail)
                .WithMany(p => p.BillingHeaders)
                .HasForeignKey(d => d.FinyearDetailId)
                .HasConstraintName("billing_header_finyeardetailid_fkey");

            entity.HasOne(d => d.AdminHierarchy)
                .WithMany(p => p.BillingHeaders)
                .HasForeignKey(d => d.AdminHierarchyId)
                .HasConstraintName("billing_header_adminhierarchyid_fkey");

            entity.HasIndex(e => new { e.ConsumerId, e.TariffCategoryId, e.BillingGroupId, e.FinyearId, e.FinyearDetailId })
                .HasDatabaseName("ix_billing_header_consumer_tariff_billinggroup_finyearid_finyeardetail");

            entity.HasIndex(e => new { e.BillNo, e.ConsumerId }, "uk_billno_consumerid").IsUnique();

            entity.Property(b => b.BillNo).HasDefaultValueSql("NEXTVAL('billing_header_billno_seq')");

            entity.HasIndex(e => e.BillNo, "ix_billing_header_bill_no").IsUnique();
        }
    }
}

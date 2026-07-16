using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    internal class PaymentCollectionConfiguration : IEntityTypeConfiguration<Paymentcollection>
    {
        public void Configure(EntityTypeBuilder<Paymentcollection> entity)
        {
            entity.HasKey(e => e.Paymentcollectionid).HasName("paymentcollection_pkey");

            entity.ToTable("payment_collection", "trans");

            entity.Property(e => e.Paymentcollectionid).UseIdentityAlwaysColumn().HasColumnName("payment_collection_id");
            entity.Property(e => e.Billinggroupid).HasColumnName("billing_group_id");
            entity.Property(e => e.Billrefid).HasColumnName("bill_refid");
            entity.Property(e => e.BillingHeaderId).HasColumnName("billing_header_id");
            //entity.Property(e => e.Chequedate).HasColumnName("cheque_date");
            //entity.Property(e => e.Chequeno).HasColumnType("character varying").HasColumnName("cheque_no");
            entity.Property(e => e.Consumerid).HasColumnName("consumer_id");
            entity.Property(e => e.Divisionid).HasColumnName("division_id");
            entity.Property(e => e.AdminHierarchyId).HasColumnName("admin_hierarchy_id");
            //entity.Property(e => e.Draweebank).HasColumnType("character varying").HasColumnName("drawee_bank");
            entity.Property(e => e.Dueamount).HasPrecision(12, 3).HasColumnName("due_amount");
            entity.Property(e => e.Paidamount).HasPrecision(12, 3).HasColumnName("paid_amount");
            entity.Property(e => e.Payableamount).HasPrecision(12, 3).HasColumnName("payable_amount");
            //entity.Property(e => e.Paymentcollectiondate).HasColumnName("payment_collection_date");
            entity.Property(e => e.Paymentcollectionmonth).HasColumnName("payment_collection_month");
            entity.Property(e => e.Paymentcollectionstatus).HasColumnType("character varying").HasColumnName("payment_collection_status");
            entity.Property(e => e.Paymentcollectionyear).HasColumnName("payment_collection_year");
            //entity.Property(e => e.Paymentmode).HasColumnType("character varying").HasColumnName("payment_mode");
            entity.Property(e => e.Subdivisionid).HasColumnName("sub_division_id");
            //entity.Property(e => e.Trasactiondate).HasColumnName("trasaction_date");
            //entity.Property(e => e.Trasactionno).HasColumnType("character varying").HasColumnName("trasaction_no");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.Prvconsumerid).HasColumnName("prv_consumer_id");
            //entity.Property(e => e.ReceiptRefNo).HasColumnName("receipt_refno");
            //entity.Property(e => e.Gateway).HasColumnName("gateway");
            //entity.Property(e => e.Utilitytype).HasColumnName("utility_type");

            entity.Property(e => e.Finyearid).HasColumnName("finyear_id");
            entity.Property(e => e.Finyeardetailid).HasColumnName("finyear_detail_id");
            entity.Property(e => e.CancelReason).HasColumnName("cancel_reason");
            entity.Property(e => e.CancelOtherReason).HasColumnName("cancel_other_reason");
            entity.Property(e => e.CancelReasonId).HasColumnName("cancel_reason_id");

            //entity.Property(e => e.FileId).HasColumnName("fileid");
            //entity.HasOne(d => d.File)
            //    .WithMany(p => p.Paymentcollections)
            //    .HasForeignKey(d => d.FileId)
            //    .HasConstraintName("fk_paymentcollection_fileid");

            entity.HasOne(d => d.BillingHeader)
                .WithMany(p => p.Paymentcollections)
                .HasForeignKey(p => p.BillingHeaderId)
                .HasConstraintName("fk_paymentcollection_billingheader");

            entity.HasOne(d => d.AdminHierarchy)
                .WithMany(p => p.Paymentcollections)
                .HasForeignKey(d => d.AdminHierarchyId)
                .HasConstraintName("fk_paymentcollection_adminhierarchy");

            entity.HasOne(d => d.Billinggroup)
                .WithMany(p => p.Paymentcollections)
                .HasForeignKey(d => d.Billinggroupid)
                .HasConstraintName("fk_paymentcollection_billinggroup");

            // Indexes for quick lookup on bill_refid and billing_header_id
            entity.HasIndex(e => e.Billrefid).HasDatabaseName("idx_payment_collection_bill_refid");
            entity.HasIndex(e => e.BillingHeaderId).HasDatabaseName("idx_payment_collection_billing_header_id");
        }
    }
}
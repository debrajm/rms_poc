using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class MonthlyPaymentProcessConfiguration : IEntityTypeConfiguration<Monthlypaymentprocess>
    {
        public void Configure(EntityTypeBuilder<Monthlypaymentprocess> entity)
        {
            entity.HasKey(e => e.Monthlypaymentprocessid).HasName("monthlypaymentprocess_pkey");

            entity.ToTable("monthly_payment_process", "trans");

            entity.Property(e => e.Monthlypaymentprocessid).UseIdentityAlwaysColumn().HasColumnName("monthly_payment_process_id");
            entity.Property(e => e.Billinggroupid).HasColumnName("billing_group_id");
            entity.Property(e => e.Consumerid).HasColumnName("consumer_id");
            entity.Property(e => e.Divisionid).HasColumnName("division_id");
            entity.Property(e => e.Dueamount).HasPrecision(12, 3).HasColumnName("due_amount");
            entity.Property(e => e.Monthlypaymentprocessmonth).HasColumnName("monthly_payment_process_month");
            entity.Property(e => e.Monthlypaymentprocessyear).HasColumnName("monthly_payment_process_year");
            entity.Property(e => e.Paidamount).HasPrecision(12, 3).HasColumnName("paid_amount");
            entity.Property(e => e.Payableamount).HasPrecision(12, 3).HasColumnName("payable_amount");
            entity.Property(e => e.Paymentcollectionid).HasColumnName("payment_collection_id");
            entity.Property(e => e.Paymentprocessdate).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("payment_process_date");
            entity.Property(e => e.Paymentprocessstatus).HasColumnType("character varying").HasColumnName("payment_process_status");
            entity.Property(e => e.Subdivisionid).HasColumnName("sub_division_id");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariff_category_id");
            entity.Property(e => e.Totaladjustmentamount).HasPrecision(12, 3).HasColumnName("total_adjustment_amount");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.Property(e => e.Finyearid).HasColumnName("finyear_id");
            entity.Property(e => e.Finyeardetailid).HasColumnName("finyear_detail_id");

            entity.HasOne(d => d.Paymentcollection).WithMany(p => p.Monthlypaymentprocesses)
                .HasForeignKey(d => d.Paymentcollectionid)
                .HasConstraintName("monthlypaymentprocess_paymentcollectionid_fkey");
        }
    }
}

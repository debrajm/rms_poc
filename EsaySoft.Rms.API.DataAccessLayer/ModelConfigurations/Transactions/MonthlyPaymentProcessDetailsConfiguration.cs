using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class MonthlyPaymentProcessDetailsConfiguration : IEntityTypeConfiguration<Monthlypaymentprocessdetail>
    {
        public void Configure(EntityTypeBuilder<Monthlypaymentprocessdetail> entity)
        {
            entity.HasKey(e => e.Monthlypaymentprocessdetailid).HasName("monthlypaymentprocessdetail_pkey");

            entity.ToTable("monthly_payment_process_detail", "trans");

            entity.Property(e => e.Monthlypaymentprocessdetailid).UseIdentityAlwaysColumn().HasColumnName("monthly_payment_process_detail_id");
            entity.Property(e => e.Componentamount).HasPrecision(12, 3).HasColumnName("component_amount");
            entity.Property(e => e.Componentdueamount).HasPrecision(12, 3).HasColumnName("component_due_amount");
            entity.Property(e => e.Componentpaidamount).HasPrecision(12, 3).HasColumnName("component_paid_amount");
            entity.Property(e => e.Monthlypaymentprocessid).HasColumnName("monthly_payment_process_id");
            entity.Property(e => e.Paymentadjustmentdate).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("payment_adjustment_date");
            entity.Property(e => e.Paymentcollectionid).HasColumnName("payment_collection_id");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariff_category_id");
            entity.Property(e => e.Tariffcomponentid).HasColumnName("tariff_component_id");
            entity.Property(e => e.Totaladjustmentamount).HasPrecision(12, 3).HasColumnName("total_adjustment_amount");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.Paymentprocessstatus).HasColumnName("payment_process_status");

            entity.HasOne(d => d.Monthlypaymentprocess).WithMany(p => p.Monthlypaymentprocessdetails)
                .HasForeignKey(d => d.Monthlypaymentprocessid)
                .HasConstraintName("monthlypaymentprocessdetail_monthlypaymentprocessid_fkey");
        }
    }
}

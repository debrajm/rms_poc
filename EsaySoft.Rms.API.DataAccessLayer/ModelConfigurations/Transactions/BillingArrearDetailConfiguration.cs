using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class BillingArrearDetailConfiguration : IEntityTypeConfiguration<BillingArrearDetail>
    {
        public void Configure(EntityTypeBuilder<BillingArrearDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_billing_arrear_detail_id");

            entity.ToTable("billing_arrear_detail", "trans");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.BillHeaderId).HasColumnName("bill_header_id");
            entity.Property(e => e.BillNo).HasColumnName("bill_no");
            entity.Property(e => e.ArrearBillHeaderId).HasColumnName("arrear_bill_header_id");
            entity.Property(e => e.ArrearBillNo).HasColumnName("arrear_bill_no");
            entity.Property(e => e.ArrearAmount).HasColumnType("numeric(18,3)").HasColumnName("arrear_amount");
            entity.Property(e => e.BillDate).HasColumnName("bill_date").HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.BillHeader)
                .WithMany(p => p.BillingArrearDetails)
                .HasForeignKey(d => d.BillHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_billing_arrear_detail_bill_header_id");

            entity.HasOne(d => d.ArrearBillHeader)
                .WithMany(p => p.ArrearBillBillingArrearDetails)
                .HasForeignKey(d => d.ArrearBillHeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_billing_arrear_detail_arrear_bill_header_id");

            entity.HasIndex(e => e.BillHeaderId, "ix_billing_arrear_detail_bill_header_id");
            entity.HasIndex(e => e.ArrearBillHeaderId, "ix_billing_arrear_detail_arrear_bill_header_id");

        }
    }
}
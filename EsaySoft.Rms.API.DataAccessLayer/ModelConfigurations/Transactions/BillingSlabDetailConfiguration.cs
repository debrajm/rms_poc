using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class BillingSlabDetailConfiguration : IEntityTypeConfiguration<BillingSlabDetail>
    {
        public void Configure(EntityTypeBuilder<BillingSlabDetail> entity)
        {
            entity.HasKey(e => e.SlabDetailId).HasName("pk_billing_slab_detail_id");

            entity.ToTable("billing_slab_detail", "trans");

            entity.Property(e => e.SlabDetailId)
                .UseIdentityAlwaysColumn().HasColumnName("slab_detail_id");

            entity.Property(e => e.BillingDetailId).HasColumnName("bill_detail_id");
            entity.Property(e => e.BillNo).HasColumnName("bill_no");
            entity.Property(e => e.MinUnit).HasColumnName("min_unit");
            entity.Property(e => e.MaxUnit).HasColumnName("max_unit");
            entity.Property(e => e.UnitPrice).HasPrecision(10, 3).HasColumnName("unit_price");
            entity.Property(e => e.ConsumeUnit).HasColumnName("consume_unit");
            entity.Property(e => e.UnitAmount).HasPrecision(18, 3).HasColumnName("unit_amount");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.RateSlabDetailId).HasColumnName("rate_slab_detail_id");

            entity.HasOne(d => d.BillingDetail)
                .WithMany(p => p.GenerateBillSlabDetail)
                .HasForeignKey(d => d.BillingDetailId)
                .HasConstraintName("generatebillslabdetail_billdetailid_fkey");

            entity.HasOne(d => d.RateSlabDetail)
                .WithMany(p => p.BillSlabDetails)
                .HasForeignKey(d => d.RateSlabDetailId)
                .HasConstraintName("billingslabdetail_rateslabdetailid_fkey");

            entity.HasIndex(e => new { e.BillingDetailId, e.BillNo } ).HasDatabaseName("ix_billdetailid_billhdrid");
        }
    }
}
using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class BillingDetailConfiguration : IEntityTypeConfiguration<BillingDetail>
    {
        public void Configure(EntityTypeBuilder<BillingDetail> entity)
        {
            entity.HasKey(e => e.BillingDetailId).HasName("pk_billing_detail_id");

            entity.ToTable("billing_detail", "trans");

            entity.Property(e => e.BillingDetailId)
                .UseIdentityAlwaysColumn().HasColumnName("bill_detail_id");
            entity.Property(e => e.BillHeaderId).HasColumnName("bill_header_id");
            entity.Property(e => e.BillNo).HasColumnName("bill_no");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            entity.Property(e => e.TariffComponentId).HasColumnName("tariff_component_id");
            entity.Property(e => e.SlabType).HasMaxLength(50).HasColumnName("slab_type");
            entity.Property(e => e.UnitPercent).HasColumnName("unit_percent");
            entity.Property(e => e.ComponentRebateId).HasColumnName("component_rebate_id");
            entity.Property(e => e.TotalPrice).HasPrecision(18, 3).HasColumnName("total_price");
            entity.Property(e => e.ComponentRebateAmount).HasPrecision(18, 3).HasColumnName("component_rebate_amount");
            entity.Property(e => e.CalculatedAmount).HasPrecision(18, 3).HasColumnName("calculated_amount");
            entity.Property(e => e.DueAmount).HasPrecision(18, 3).HasColumnName("due_amount");
            entity.Property(e => e.BillStatus).HasColumnName("bill_status");
            entity.Property(e => e.UnitConsume).HasColumnName("unit_consume");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.ComponentSubsidyAmount).HasPrecision(18, 3).HasColumnName("component_subsidy_amount");
            entity.HasOne(d => d.BillHeader)
                .WithMany(p => p.BillingDetails)
                .HasForeignKey(d => d.BillHeaderId)
                .HasConstraintName("generatebilldetail_billhdrid_fkey");

            entity.HasOne(d => d.TariffCategory)
                .WithMany(p => p.BillingDetails)
                .HasForeignKey(d => d.TariffCategoryId)
                .HasConstraintName("generatebilldetail_tariffcategoryid_fkey");

            entity.HasOne(d => d.TariffComponent)
                .WithMany(p => p.BillingDetails)
                .HasForeignKey(d => d.TariffComponentId)
                .HasConstraintName("generatebilldetail_tariffcomponentid_fkey");

            entity.HasIndex(e => new { e.BillHeaderId, e.TariffCategoryId, e.TariffComponentId } ).HasDatabaseName("ix_billhdrid_tariffcatid_tariffcompid").IsUnique();
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class BillingRebateDetailConfiguration : IEntityTypeConfiguration<BillingRebateDetail>
    {
        public void Configure(EntityTypeBuilder<BillingRebateDetail> entity)
        {
            entity.HasKey(e => e.RebatedDtailid).HasName("pk_billing_rebate_detail_id");

            entity.ToTable("billing_rebate_detail", "trans");

            entity.Property(e => e.RebatedDtailid)
                .UseIdentityAlwaysColumn().HasColumnName("rebate_detail_id");

            entity.Property(e => e.RebateId).HasColumnName("rebate_id");
            entity.Property(e => e.BillingHeaderId).HasColumnName("billing_header_id");
            entity.Property(e => e.BillNo).HasColumnName("bill_no");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            entity.Property(e => e.RebateAmount).HasPrecision(18, 3).HasColumnName("rebate_amount");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.SubsidyAmount).HasPrecision(18, 3).HasColumnName("subsidy_amount");

            entity.HasOne(d => d.BillingHeader)
                .WithMany(p => p.GetBillingRebateDetails)
                .HasForeignKey(d => d.BillingHeaderId)
                .HasConstraintName("generatebillrebatedetail_billhdrid_fkey");

            entity.HasOne(d => d.Rebate)
                .WithMany(p => p.BillingRebateDetails)
                .HasForeignKey(d => d.RebateId)
                .HasConstraintName("generatebillrebatedetail_rebateid_fkey");

            entity.HasOne(d => d.TariffCategory)
                .WithMany(p => p.BillingRebateDetails)
                .HasForeignKey(d => d.TariffCategoryId)
                .HasConstraintName("generatebillrebatedetail_tariffcategoryid_fkey");

            entity.HasIndex(e => new { e.RebateId, e.BillingHeaderId, e.TariffCategoryId }).HasDatabaseName("ix_rebateid_billhdrid_tariffcatid");
            entity.HasIndex(e => new { e.RebateId, e.BillingHeaderId, e.BillNo, e.TariffCategoryId }).HasDatabaseName("ix_rebateid_billhdrid_billno_tariffcatid").IsUnique();
        }
    }
}
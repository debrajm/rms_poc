using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class SecurityDepositConfiguration : IEntityTypeConfiguration<SecurityDeposit>
    {
        public void Configure(EntityTypeBuilder<SecurityDeposit> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_security_deposit");

            entity.ToTable("security_deposit", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.TariffId).HasColumnName("tariff_id");
            entity.Property(e => e.SupplyTypeId).HasColumnName("supply_type_id");
            entity.Property(e => e.FromLoad).HasColumnType("numeric(12,2)").HasColumnName("from_load");
            entity.Property(e => e.ToLoad).HasColumnType("numeric(12,2)").HasColumnName("to_load");
            entity.Property(e => e.FromDate).HasColumnType("date").HasColumnName("from_date");
            entity.Property(e => e.ToDate).HasColumnType("date").HasColumnName("to_date");
            entity.Property(e => e.AmountTypeId).HasColumnName("amount_type_id");
            entity.Property(e => e.FixedAmount).HasColumnType("numeric(12,2)").HasColumnName("fixed_amount");
            entity.Property(e => e.MaxSecurityAmount).HasColumnType("numeric(12,2)").HasColumnName("max_security_amount");
            entity.Property(e => e.LoadFactorRate).HasColumnType("numeric(12,4)").HasColumnName("load_factor_rate");
            entity.Property(e => e.MonthCount).HasColumnName("month_count");
            entity.Property(e => e.Expression).HasColumnType("text").HasColumnName("expression");
            
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Tariff)
                .WithMany(p => p.SecurityDeposits)
                .HasForeignKey(d => d.TariffId)
                .HasConstraintName("fk_security_deposit_tariffcategory");

            entity.HasOne(d => d.SupplyType)
                .WithMany(p => p.SecurityDeposits)
                .HasForeignKey(d => d.SupplyTypeId)
                .HasConstraintName("fk_security_deposit_supplytype");

            entity.HasIndex(e => new { e.TariffId, e.SupplyTypeId, e.FromLoad, e.ToLoad, e.FromDate, e.ToDate }, "uk_security_deposit").IsUnique();

        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class CompanyBankConfiguration : IEntityTypeConfiguration<CompanyBank>
    {
        public void Configure(EntityTypeBuilder<CompanyBank> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_company_bank");

            entity.ToTable("company_bank", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.BankName).IsRequired().HasMaxLength(100).HasColumnName("bank_name");
            entity.Property(e => e.AccountType).HasColumnName("account_type");
            entity.Property(e => e.AccountNo).IsRequired().HasMaxLength(30).HasColumnName("account_no");
            entity.Property(e => e.IFSCCode).IsRequired().HasMaxLength(20).HasColumnName("ifsc_code");
            entity.Property(e => e.BranchAddress).HasMaxLength(300).HasColumnName("branch_address");
            entity.Property(e => e.IsDefault).HasDefaultValue(false).HasColumnName("is_default");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Company).WithMany(p => p.CompanyBanks)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_company_bank_company");

        }
    }
}
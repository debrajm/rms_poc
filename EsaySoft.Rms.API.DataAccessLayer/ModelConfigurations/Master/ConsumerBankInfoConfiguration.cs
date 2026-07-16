using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerBankInfoConfiguration : IEntityTypeConfiguration<ConsumerBankInfo>
    {
        public void Configure(EntityTypeBuilder<ConsumerBankInfo> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_consumer_bank_info");

            entity.ToTable("consumer_bank_info", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.BankId).HasColumnName("bank_id");
            entity.Property(e => e.AccountTypeId).HasColumnName("account_type_id");
            entity.Property(e => e.AccountNo).HasMaxLength(50).HasColumnName("account_no");
            entity.Property(e => e.AccountHolderName).HasMaxLength(100).HasColumnName("account_holder_name");
            entity.Property(e => e.MICR).HasMaxLength(20).HasColumnName("micr");
            entity.Property(e => e.IsPrimary).HasDefaultValue(false).HasColumnName("is_primary");
            entity.Property(e => e.IsVerified).HasDefaultValue(false).HasColumnName("is_verified");
            entity.Property(e => e.VerifiedDate).HasColumnName("verified_date");
            entity.Property(e => e.VerifiedBy).HasMaxLength(100).HasColumnName("verified_by");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.ConsumerBankInfos)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("fk_consumer_bank_info_consumer");

            entity.HasOne(d => d.Bank)
                .WithMany(p => p.ConsumerBankInfos)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("fk_consumer_bank_info_bank");

        }
    }
}



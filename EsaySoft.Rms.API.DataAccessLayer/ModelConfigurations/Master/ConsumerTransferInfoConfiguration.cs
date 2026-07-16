using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerTransferInfoConfiguration : IEntityTypeConfiguration<ConsumerTransferInfo>
    {
        public void Configure(EntityTypeBuilder<ConsumerTransferInfo> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_consumer_transfer_info");

            entity.ToTable("consumer_transfer_info", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.ConsumerTransferTypeId).HasColumnName("consumer_transfer_type_id");
            entity.Property(e => e.NewConsumerNo).HasMaxLength(50).HasColumnName("new_consumer_no");
            entity.Property(e => e.PremiseNo).HasMaxLength(50).HasColumnName("premise_no");
            entity.Property(e => e.BusinessPartnetNo).HasMaxLength(100).HasColumnName("business_partner_no");
            entity.Property(e => e.UtilityCompanyId).HasColumnName("utility_company_id");
            entity.Property(e => e.UtilityCompanyName).HasMaxLength(100).HasColumnName("utility_company_name");
            entity.Property(e => e.TransferFromDate).HasColumnName("transfer_date");
            entity.Property(e => e.TransferEndDate).HasColumnName("transfer_end_date");
            entity.Property(e => e.Remarks).HasMaxLength(500).HasColumnName("remarks");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.ConsumerTransferInfos)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("fk_consumer_transfer_info_consumer_id");

            entity.HasOne(d => d.UtilityCompany)
                .WithMany(p => p.ConsumerTransferInfos)
                .HasForeignKey(d => d.UtilityCompanyId)
                .HasConstraintName("fk_consumer_transfer_info_utility_company_id");
        }
    }
}

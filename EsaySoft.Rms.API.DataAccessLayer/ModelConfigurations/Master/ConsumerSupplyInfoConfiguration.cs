using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerSupplyInfoConfiguration : IEntityTypeConfiguration<ConsumerSupplyInfo>
    {
        public void Configure(EntityTypeBuilder<ConsumerSupplyInfo> entity)
        {
            entity.HasKey(e => e.ConsumerSupplyInfoId).HasName("consumersupplyinfo_pkey");

            entity.ToTable("consumer_supply_info", "master");

            entity.Property(e => e.ConsumerSupplyInfoId).UseIdentityAlwaysColumn().HasColumnName("consumer_supply_info_id");

            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.ConnectionTypeId).HasColumnName("connection_type_id");
            entity.Property(e => e.VoltageLevel).HasColumnName("voltage_level");
            entity.Property(e => e.TariffId).HasColumnName("tariff_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Classification).HasColumnName("classification");
            entity.Property(e => e.PaymentTypeId).HasColumnName("payment_type_id");
            entity.Property(e => e.ConnectionStatusId).HasColumnName("connection_status_id");
            entity.Property(e => e.SanctionedLoad).HasColumnName("sanctioned_load");
            entity.Property(e => e.ConnectedLoad).HasColumnName("connected_load");
            entity.Property(e => e.ContractDemand).HasColumnName("contract_demand");
            entity.Property(e => e.LoadTypeId).HasColumnName("load_type_id");
            entity.Property(e => e.MeterLocationid).HasColumnName("meter_location_id");
            entity.Property(e => e.ConnectedCTRatio).HasColumnName("connected_ct_ratio");
            entity.Property(e => e.ConnectedPTRatio).HasColumnName("connected_pt_ratio");
            entity.Property(e => e.ConnectedTo).HasColumnName("connected_to");
            entity.Property(e => e.ServiceStartDate).HasColumnName("service_start_date");
            entity.Property(e => e.TariffApplicableOn).HasColumnName("tariff_applicable_on");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.ConsumerSupplyInfos)
                .HasForeignKey(d => d.ConsumerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consumersupplyinfo_consumerid_fkey");

            entity.HasOne(d => d.Tariff)
                .WithMany(p => p.ConsumerSupplyInfos)
                .HasForeignKey(d => d.TariffId)
                .HasConstraintName("consumersupplyinfo_tariffid_fkey");

            entity.HasOne(d => d.ConnectionType)
                .WithMany(p => p.ConsumerSupplyInfos)
                .HasForeignKey(d => d.ConnectionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("consumersupplyinfo_connectiontypeid_fkey");
        }
    }
}

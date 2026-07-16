using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerMeterInstallationInfoConfiguration : IEntityTypeConfiguration<ConsumerMeterInstallationInfo>
    {
        public void Configure(EntityTypeBuilder<ConsumerMeterInstallationInfo> entity)
        {
            entity.HasKey(e => e.ConsumerMeterInstallationInfoId).HasName("consumermeterinstallationinfo_pkey");

            entity.ToTable("consumer_meter_installation_info", "master");

            entity.Property(e => e.ConsumerMeterInstallationInfoId).UseIdentityAlwaysColumn().HasColumnName("consumer_meter_installation_info_id");

            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.MeterId).HasColumnName("meter_id");

            entity.Property(e => e.HouseNo).HasColumnName("house_no");
            entity.Property(e => e.AddressLine1).HasColumnName("address_line1");
            entity.Property(e => e.AddressLine2).HasColumnName("address_line2");
            entity.Property(e => e.Landmark).HasColumnName("landmark");
            entity.Property(e => e.PostalCode).HasColumnName("postal_code");
            entity.Property(e => e.TownVillage).HasColumnName("town_village");
            entity.Property(e => e.District).HasColumnName("district");
            entity.Property(e => e.StateName).HasColumnName("state");
            entity.Property(e => e.CountryName).HasColumnName("country");
            entity.Property(e => e.FullAddress).HasColumnName("full_address");
            entity.Property(e => e.StreetId).HasColumnName("street_id");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.StateId).HasColumnName("state_id");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.PremiseId).HasMaxLength(100).HasColumnName("premise_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.ConsumerMeterInstallationInfos)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("consumermeterinstallationinfo_consumerid_fkey");

            entity.HasOne(d => d.Meter)
                .WithMany(p => p.ConsumerMeterInstallationInfos)
                .HasForeignKey(d => d.MeterId)
                .HasConstraintName("consumermeterinstallationinfo_meterid_fkey");

            entity.HasOne(d => d.Street)
                .WithMany(p => p.ConsumerMeterInstallationInfos)
                .HasForeignKey(d => d.StreetId)
                .HasConstraintName("consumermeterinstallationinfo_streetid_fkey");

            entity.HasOne(d => d.City)
                .WithMany(p => p.ConsumerMeterInstallationInfos)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("consumermeterinstallationinfo_cityid_fkey");

            entity.HasOne(d => d.State)
                .WithMany(p => p.ConsumerMeterInstallationInfos)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("consumermeterinstallationinfo_stateid_fkey");

            entity.HasOne(d => d.Country)
                .WithMany(p => p.ConsumerMeterInstallationInfos)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("consumermeterinstallationinfo_countryid_fkey");
        }
    }
}

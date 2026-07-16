using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerImportDumpConfiguration : IEntityTypeConfiguration<ConsumerImportDump>
    {
        public void Configure(EntityTypeBuilder<ConsumerImportDump> entity)
        {
            entity.HasKey(e => e.Id).HasName("consumer_import_dump_pkey");

            entity.ToTable("consumer_import_dump", "master");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.ConsumerCode).HasColumnName("consumer_code");
            entity.Property(e => e.LegacyConsumerCode).HasColumnName("legacy_consumer_code");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.Salutation).HasColumnName("salutation");
            entity.Property(e => e.ConsumerName).HasColumnName("consumer_name");
            entity.Property(e => e.BillingAddressLine1).HasColumnName("billing_address_line1");
            entity.Property(e => e.BillingAddressLine2).HasColumnName("billing_address_line2");
            entity.Property(e => e.BillingLandmark).HasColumnName("billing_landmark");
            entity.Property(e => e.BillingPostCode).HasColumnName("billing_postcode");
            entity.Property(e => e.BillingTownVillage).HasColumnName("billing_town_village");
            entity.Property(e => e.BillingDistrict).HasColumnName("billing_district");
            entity.Property(e => e.BillingStateRegion).HasColumnName("billing_state_region");
            entity.Property(e => e.BillingCountry).HasColumnName("billing_country");
            entity.Property(e => e.BillingAddress).HasColumnName("billing_address");

            entity.Property(e => e.MobileNumber).HasColumnName("mobile_number");
            entity.Property(e => e.AlternateMobileNumber).HasColumnName("alternate_mobile_number");
            entity.Property(e => e.LandlineNumber).HasColumnName("landline_number");

            entity.Property(e => e.EmailID).HasColumnName("email_id");
            entity.Property(e => e.AlternateEmailID).HasColumnName("alternate_email_id");

            entity.Property(e => e.ConsumerPriority).HasColumnName("consumer_priority");
            entity.Property(e => e.InstallationAddressLine1).HasColumnName("installation_address_line1");
            entity.Property(e => e.InstallationAddressLine2).HasColumnName("installation_address_line2");
            entity.Property(e => e.InstallationLandmark).HasColumnName("installation_landmark");
            entity.Property(e => e.InstallationPostCode).HasColumnName("installation_postcode");
            entity.Property(e => e.InstallationTownVillage).HasColumnName("installation_town_village");
            entity.Property(e => e.InstallationDistrict).HasColumnName("installation_district");
            entity.Property(e => e.InstallationStateRegion).HasColumnName("installation_state_region");
            entity.Property(e => e.InstallationCountry).HasColumnName("installation_country");
            entity.Property(e => e.InstallationAddress).HasColumnName("installation_address");

            entity.Property(e => e.Lattitude).HasColumnName("lattitude");
            entity.Property(e => e.Longitude).HasColumnName("longitude");

            entity.Property(e => e.OfficeCode).HasColumnName("office_code");
            entity.Property(e => e.OfficeName).HasColumnName("office_name");

            entity.Property(e => e.AreaType).HasColumnName("area_type");
            entity.Property(e => e.SubStationPRSCode).HasColumnName("substation_prs_code");
            entity.Property(e => e.SubStationPRSName).HasColumnName("substation_prs_name");
            entity.Property(e => e.FeederGasMainCode).HasColumnName("feeder_gas_main_code");
            entity.Property(e => e.FeederGasMainName).HasColumnName("feeder_gas_main_name");
            entity.Property(e => e.DTRegulatorCode).HasColumnName("dt_regulator_code");
            entity.Property(e => e.DTRegulatorName).HasColumnName("dt_regulator_name");


            entity.Property(e => e.ConnectionType).HasColumnName("connection_type");
            entity.Property(e => e.VoltageLevel).HasColumnName("voltage_level");
            entity.Property(e => e.TariffCode).HasColumnName("tariff_code");
            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.Classification).HasColumnName("classification");
            entity.Property(e => e.PaymentType).HasColumnName("payment_type");
            entity.Property(e => e.NetMeter).HasColumnName("net_meter");
            entity.Property(e => e.ConnectionStatus).HasColumnName("connection_status");
            entity.Property(e => e.SanctionedLoad).HasPrecision(12, 8).HasColumnName("sanctioned_load");
            entity.Property(e => e.ConnectedLoad).HasPrecision(12, 8).HasColumnName("connected_load");
            entity.Property(e => e.ContractDemand).HasColumnName("contract_demand");

            entity.Property(e => e.LoadType).HasColumnName("load_type");
            entity.Property(e => e.Phase).HasColumnName("phase");
            entity.Property(e => e.MSN).HasColumnName("msn");
            entity.Property(e => e.MeterMake).HasColumnName("meter_make");
            entity.Property(e => e.MeterCTRatio).HasColumnName("meter_ct_ratio");
            entity.Property(e => e.MeterPTRatio).HasColumnName("meter_pt_ratio");
            entity.Property(e => e.MF).HasColumnName("mf");
            entity.Property(e => e.DisplayDigit).HasColumnName("display_digit");
            entity.Property(e => e.CommunicationType).HasColumnName("communication_type");
            entity.Property(e => e.MeterLocation).HasColumnName("meter_location");
            entity.Property(e => e.ConnectedCTRatio).HasColumnName("connected_ct_ratio");
            entity.Property(e => e.ConnectedPTRatio).HasColumnName("connected_pt_ratio");
            entity.Property(e => e.ConnectedTo).HasColumnName("connected_to");
            entity.Property(e => e.ServiceStartDate).HasColumnName("service_start_date");

            entity.Property(e => e.BillDay).HasColumnName("bill_day");
            entity.Property(e => e.BillCycle).HasColumnName("bill_cycle");
            entity.Property(e => e.BillingGroup).HasColumnName("billing_group");

            entity.Property(e => e.UtilityType).HasColumnName("utility_type");
            entity.Property(e => e.Isvalidate).HasColumnName("is_validate");
            entity.Property(e => e.Isapprove).HasColumnName("is_approve");
            entity.Property(e => e.Isprocess).HasColumnName("is_process");
            entity.Property(e => e.ValidationMessage).HasColumnType("jsonb").HasColumnName("validation_message");
            entity.Property(e => e.mdmconsumerid).HasColumnName("mdm_consumer_id");
            entity.Property(e => e.MeterInstallDate).HasColumnName("meter_install_date");
            entity.Property(e => e.GuardianName).HasColumnName("guardian_name");
            entity.Property(e => e.MeterInitialReading).HasColumnName("meter_initial_reading");

        }
    }
}

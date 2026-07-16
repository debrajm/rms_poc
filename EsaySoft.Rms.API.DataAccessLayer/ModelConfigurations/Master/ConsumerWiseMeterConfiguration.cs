using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerWiseMeterConfiguration : IEntityTypeConfiguration<ConsumerWiseMeter>
    {
        public void Configure(EntityTypeBuilder<ConsumerWiseMeter> entity)
        {
            entity.HasKey(e => e.ConsumerWiseMeterId).HasName("consumer_wise_meter_pkey");

            entity.ToTable("consumer_wise_meter", "master");

            entity.Property(e => e.ConsumerWiseMeterId).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("consumer_wise_meter_id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.MeterId).HasColumnName("meter_id");
            entity.Property(e => e.MeterNo).HasColumnName("meter_no");
            entity.Property(e => e.ConnectionType).HasColumnName("connection_type");
            entity.Property(e => e.Dtno).HasColumnName("dt_no");
            entity.Property(e => e.Poleno).HasColumnName("pole_no");
            entity.Property(e => e.Mruno).HasColumnName("mru_no");
            entity.Property(e => e.Connectionload).HasColumnName("connection_load");
            entity.Property(e => e.Sanctionload).HasColumnName("sanction_load");
            entity.Property(e => e.InitialmMeterunits).HasPrecision(12, 3).HasColumnName("initial_meter_units");
            entity.Property(e => e.LastMeterReadingUnit).HasPrecision(12, 3).HasColumnName("last_meter_reading_unit");
            entity.Property(e => e.Phase).HasColumnName("phase");
            entity.Property(e => e.MF).HasColumnName("mf");
            entity.Property(e => e.CTRatio).HasColumnName("ct_ratio").HasDefaultValue(0);
            entity.Property(e => e.PTRatio).HasColumnName("pt_ratio").HasDefaultValue(0);
            entity.Property(e => e.NetMeter).HasColumnName("net_meter").HasDefaultValue(true);
            entity.Property(e => e.MeterInstallDate).HasColumnName("meter_install_date");
            entity.Property(e => e.MeterLastUsedDate).HasColumnName("meter_last_used_date");
            entity.Property(e => e.IsActiveMeter).HasColumnName("is_active_meter").HasDefaultValue(true);
            entity.Property(e => e.Remarks).HasColumnName("remarks");
            entity.Property(e => e.MeterOwnerType).HasColumnName("meter_owner_type").HasDefaultValue(841);
            entity.Property(e => e.MeterSealNo).HasColumnName("meter_seal_no");
            entity.Property(e => e.MeterTerminalNo).HasColumnName("meter_terminal_no");
            entity.Property(e => e.MeterBoxSealNo).HasColumnName("meter_box_seal_no");
            entity.Property(e => e.MeterManufacturerYear).HasColumnName("meter_manufacturer_year");
            entity.Property(e => e.OrderNo).HasColumnName("order_no");
            entity.Property(e => e.OrderDate).HasColumnName("order_date");
            entity.Property(e => e.IsReplacement).HasColumnName("is_replacement").HasDefaultValue(false);
            entity.Property(e => e.MCODateTime).HasColumnName("mco_date_time");
            entity.Property(e => e.ReplacementReadonId).HasColumnName("replacement_reason_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer).WithMany(p => p.ConsumerWiseMeters)
                   .HasForeignKey(e => e.ConsumerId)
                   .HasConstraintName("consumer_meter_consumer_id_fkey");

            entity.HasOne(d => d.Meter).WithMany(p => p.ConsumerWiseMeters)
                     .HasForeignKey(e => e.MeterId)
                     .HasConstraintName("consumer_meter_meter_id_fkey");
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class MeterConfiguration : IEntityTypeConfiguration<Meter>
    {
        public void Configure(EntityTypeBuilder<Meter> entity)
        {
            entity.HasKey(e => e.Id).HasName("meter_pkey");

            entity.ToTable("meter", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Deviceno).HasColumnName("device_no");
            entity.Property(e => e.Meteraltid).HasColumnName("meter_alt_id");
            entity.Property(e => e.Meterid).HasColumnName("meter_id");
            entity.Property(e => e.Meterlongdesc).HasMaxLength(500).HasColumnName("meter_long_desc");
            entity.Property(e => e.Metermanufactureno).HasColumnName("meter_manufacture_no");
            entity.Property(e => e.Meterserialno).HasColumnName("meter_serial_no");
            entity.Property(e => e.Metershortdesc).HasMaxLength(250).HasColumnName("meter_short_desc");
            entity.Property(e => e.Metersyscode).HasColumnName("meter_sys_code");
            entity.Property(e => e.Metertype).HasColumnName("meter_type");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");

            entity.Property(e => e.Metermanufacturename).HasColumnName("meter_manufacture_name");
            entity.Property(e => e.Phase).HasColumnName("phase");
            entity.Property(e => e.Accuracyclass).HasColumnName("accuracy_class");
            entity.Property(e => e.Displaydigit).HasColumnName("display_digit");
            entity.Property(e => e.Currentrating).HasColumnName("current_rating");
            entity.Property(e => e.Protocol).HasColumnName("protocol");

            entity.Property(e => e.Ibval).HasColumnName("ib_val");
            entity.Property(e => e.Ibvalunit).HasColumnName("ib_valunit");
            entity.Property(e => e.Imaxval).HasColumnName("imax_val");
            entity.Property(e => e.Imaxvalunit).HasColumnName("imax_val_unit");
            entity.Property(e => e.Volumeval).HasColumnName("volume_val");
            entity.Property(e => e.Volumevalunit).HasColumnName("volume_val_unit");
            entity.Property(e => e.Qminval).HasColumnName("qmin_val");
            entity.Property(e => e.Qminvalunit).HasColumnName("qmin_val_unit");
            entity.Property(e => e.Qtval).HasColumnName("qt_val");
            entity.Property(e => e.Qtvalunit).HasColumnName("qt_valun_it");
            entity.Property(e => e.Qmaxval).HasColumnName("qmax_val");
            entity.Property(e => e.Qmaxvalunit).HasColumnName("qmax_val_unit");
            entity.Property(e => e.Pmaxval).HasColumnName("pmax_val");
            entity.Property(e => e.Pmaxvalunit).HasColumnName("pmax_val_unit");

            entity.Property(e => e.Communicationtype).HasColumnName("communication_type");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.MF).HasColumnName("mf");
            entity.Property(e => e.InitialMeterUnit).HasColumnName("initial_reading");
            entity.Property(e => e.MeterCategory).HasColumnName("meter_category").HasDefaultValue(832);
            entity.Property(e => e.TenderNo).HasColumnName("tender_no");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class MeterImportDumpConfiguration : IEntityTypeConfiguration<Meterimportdump>
    {
        public void Configure(EntityTypeBuilder<Meterimportdump> entity)
        {
            entity.HasKey(e => e.Id).HasName("meterimportdump_pkey");

            entity.ToTable("meter_import_dump", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Msn).HasColumnName("msn");
            entity.Property(e => e.Makeofmeter).HasColumnName("make_of_meter");
            entity.Property(e => e.Phase).HasColumnName("phase");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.Accuracyclass).HasPrecision(8, 3).HasColumnName("accuracy_class");
            entity.Property(e => e.Displaydigit).HasColumnName("display_digit");
            entity.Property(e => e.Currentrating).HasColumnName("current_rating");
            entity.Property(e => e.Protocol).HasColumnName("protocol");
            entity.Property(e => e.Ib).HasColumnName("ib");
            entity.Property(e => e.Imax).HasColumnName("imax");
            entity.Property(e => e.Volume).HasColumnName("volume");
            entity.Property(e => e.Qmin).HasColumnName("qmin");
            entity.Property(e => e.Qt).HasColumnName("qt");
            entity.Property(e => e.Qmax).HasColumnName("qmax");
            entity.Property(e => e.Pmax).HasColumnName("pmax");
            entity.Property(e => e.Communicationtype).HasColumnName("communication_type");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.Property(e => e.Utilitytype).HasColumnName("utility_type");
            entity.Property(e => e.Isvalidate).HasColumnName("is_validate");
            entity.Property(e => e.Isapprove).HasColumnName("is_approve");
            entity.Property(e => e.Isprocess).HasColumnName("is_process");
            entity.Property(e => e.ValidationMessage).HasColumnType("jsonb").HasColumnName("validation_message");
            entity.Property(e => e.MF).HasColumnName("mf");
            entity.Property(e => e.InitialReading).HasColumnName("initial_reading");
        }
    }
}

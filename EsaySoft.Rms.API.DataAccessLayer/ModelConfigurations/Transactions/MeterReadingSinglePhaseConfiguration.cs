using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class MeterReadingSinglePhaseConfiguration : IEntityTypeConfiguration<Meterreadingsinglephase>
    {
        public void Configure(EntityTypeBuilder<Meterreadingsinglephase> entity)
        {
            entity.HasKey(e => e.Meterreadingsinglephaseid).HasName("meterreadingsinglephase_pkey");

            entity.ToTable("meter_reading_single_phase", "trans");

            entity.Property(e => e.Meterreadingsinglephaseid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("meter_reading_single_phase_id");

            entity.Property(e => e.Kvahexp).HasPrecision(12, 8).HasColumnName("kvah_exp");
            entity.Property(e => e.Kvahimp).HasPrecision(12, 8).HasColumnName("kvah_imp");
            entity.Property(e => e.Kvahimp1).HasPrecision(12, 8).HasColumnName("kvah_imp1");
            entity.Property(e => e.Kvahimp2).HasPrecision(12, 8).HasColumnName("kvah_imp2");
            entity.Property(e => e.Kvahimp3).HasPrecision(12, 8).HasColumnName("kvah_imp3");
            entity.Property(e => e.Kvahimp4).HasPrecision(12, 8).HasColumnName("kvah_imp4");
            entity.Property(e => e.Kvahimp5).HasPrecision(12, 8).HasColumnName("kvah_imp5");
            entity.Property(e => e.Kvahimp6).HasPrecision(12, 8).HasColumnName("kvah_imp6");
            entity.Property(e => e.Kvahimp7).HasPrecision(12, 8).HasColumnName("kvah_imp7");
            entity.Property(e => e.Kvahimp8).HasPrecision(12, 8).HasColumnName("kvah_imp8");
            entity.Property(e => e.Kvahvalueapparentpwr).HasPrecision(8, 3).HasColumnName("kvah_value_apparent_pwr");
            entity.Property(e => e.Kwhexp).HasPrecision(12, 8).HasColumnName("kwh_exp");
            entity.Property(e => e.Kwhimp).HasPrecision(12, 8).HasColumnName("kwh_imp");
            entity.Property(e => e.Kwhimp1).HasPrecision(12, 8).HasColumnName("kwh_imp1");
            entity.Property(e => e.Kwhimp2).HasPrecision(12, 8).HasColumnName("kwh_imp2");
            entity.Property(e => e.Kwhimp3).HasPrecision(12, 8).HasColumnName("kwh_imp3");
            entity.Property(e => e.Kwhimp4).HasPrecision(12, 8).HasColumnName("kwh_imp4");
            entity.Property(e => e.Kwhimp5).HasPrecision(12, 8).HasColumnName("kwh_imp5");
            entity.Property(e => e.Kwhimp6).HasPrecision(12, 8).HasColumnName("kwh_imp6");
            entity.Property(e => e.Kwhimp7).HasPrecision(12, 8).HasColumnName("kwh_imp7");
            entity.Property(e => e.Kwhimp8).HasPrecision(12, 8).HasColumnName("kwh_imp8");
            entity.Property(e => e.Kwhvalueactualpwr).HasPrecision(8, 3).HasColumnName("kwh_value_actual_pwr");
            entity.Property(e => e.Mdkvaexp).HasPrecision(12, 8).HasColumnName("mdkva_exp");
            entity.Property(e => e.Mdkvaexpts).HasColumnName("mdkva_expts"); 
            entity.Property(e => e.Mdkvaimp).HasPrecision(12, 10).HasColumnName("mdkva_imp");
            entity.Property(e => e.Mdkvaimpts).HasColumnName("mdkva_impts"); 
            entity.Property(e => e.Mdkwexp).HasPrecision(12, 8).HasColumnName("mdkw_exp");
            entity.Property(e => e.Mdkwexpts).HasColumnName("mdkw_expts");
            entity.Property(e => e.Mdkwimp).HasPrecision(12, 10).HasColumnName("mdkw_imp");
            entity.Property(e => e.Mdkwimpts).HasColumnName("mdkw_impts");
            entity.Property(e => e.Meterserialno).IsRequired().HasColumnName("meter_serial_no");
            entity.Property(e => e.Pf).HasPrecision(12, 10).HasColumnName("pf");
            entity.Property(e => e.Phase).HasColumnName("phase");
            entity.Property(e => e.Pwrondur).HasColumnName("pwrondur");
            entity.Property(e => e.Ts).HasColumnName("ts");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

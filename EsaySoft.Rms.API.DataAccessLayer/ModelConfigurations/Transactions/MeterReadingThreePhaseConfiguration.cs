using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class MeterReadingThreePhaseConfiguration : IEntityTypeConfiguration<Meterreadingthreephase>
    {
        public void Configure(EntityTypeBuilder<Meterreadingthreephase> entity)
        {
            entity.HasKey(e => e.Meterreadingthreephaseid).HasName("meterreadingthreephase_pkey");

            entity.ToTable("meter_reading_three_phase", "trans");

            entity.Property(e => e.Meterreadingthreephaseid).UseIdentityAlwaysColumn().HasColumnName("meter_reading_three_phase_id");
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
            entity.Property(e => e.Kvarhq1).HasPrecision(12, 8).HasColumnName("kvar_hq1");
            entity.Property(e => e.Kvarhq2).HasPrecision(12, 8).HasColumnName("kvar_hq2");
            entity.Property(e => e.Kvarhq3).HasPrecision(12, 8).HasColumnName("kvar_hq3");
            entity.Property(e => e.Kvarhq4).HasPrecision(12, 8).HasColumnName("kvar_hq4");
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
            entity.Property(e => e.Mdkvaimp1).HasPrecision(12, 8).HasColumnName("mdkva_imp1");
            entity.Property(e => e.Mdkvaimp1ts).HasColumnName("mdkva_imp1ts");
            entity.Property(e => e.Mdkvaimp2).HasPrecision(12, 8).HasColumnName("mdkva_imp2");
            entity.Property(e => e.Mdkvaimp2ts).HasColumnName("mdkva_imp2ts");
            entity.Property(e => e.Mdkvaimp3).HasPrecision(12, 8).HasColumnName("mdkva_imp3");
            entity.Property(e => e.Mdkvaimp3ts).HasColumnName("mdkva_imp3ts");
            entity.Property(e => e.Mdkvaimp4).HasPrecision(12, 8).HasColumnName("mdkva_imp4");
            entity.Property(e => e.Mdkvaimp4ts).HasColumnName("mdkva_imp4ts");
            entity.Property(e => e.Mdkvaimp5).HasPrecision(12, 8).HasColumnName("mdkva_imp5");
            entity.Property(e => e.Mdkvaimp5ts).HasColumnName("mdkva_imp5ts");
            entity.Property(e => e.Mdkvaimp6).HasPrecision(12, 8).HasColumnName("mdkva_imp6");
            entity.Property(e => e.Mdkvaimp6ts).HasColumnName("mdkva_imp6ts");
            entity.Property(e => e.Mdkvaimp7).HasPrecision(12, 8).HasColumnName("mdkva_imp7");
            entity.Property(e => e.Mdkvaimp7ts).HasColumnName("mdkva_imp7ts");
            entity.Property(e => e.Mdkvaimp8).HasPrecision(12, 8).HasColumnName("mdkva_imp8");
            entity.Property(e => e.Mdkvaimp8ts).HasColumnName("mdkva_imp8ts");
            entity.Property(e => e.Mdkvaimpts).HasColumnName("mdkva_impts");
            entity.Property(e => e.Mdkwexp).HasPrecision(12, 8).HasColumnName("mdkw_exp");
            entity.Property(e => e.Mdkwexpts).HasColumnName("mdkw_expts");
            entity.Property(e => e.Mdkwimp).HasPrecision(12, 8).HasColumnName("mdkw_imp");
            entity.Property(e => e.Mdkwimp1).HasPrecision(12, 8).HasColumnName("mdkw_imp1");
            entity.Property(e => e.Mdkwimp1ts).HasColumnName("mdkw_imp1ts");
            entity.Property(e => e.Mdkwimp2).HasPrecision(12, 8).HasColumnName("mdkw_imp2");
            entity.Property(e => e.Mdkwimp2ts).HasColumnName("mdkw_imp2ts");
            entity.Property(e => e.Mdkwimp3).HasPrecision(12, 8).HasColumnName("mdkw_imp3");
            entity.Property(e => e.Mdkwimp3ts).HasColumnName("mdkw_imp3ts");
            entity.Property(e => e.Mdkwimp4).HasPrecision(12, 8).HasColumnName("mdkw_imp4");
            entity.Property(e => e.Mdkwimp4ts).HasColumnName("mdkw_imp4ts");
            entity.Property(e => e.Mdkwimp5).HasPrecision(12, 8).HasColumnName("mdkw_imp5");
            entity.Property(e => e.Mdkwimp5ts).HasColumnName("mdkw_imp5ts");
            entity.Property(e => e.Mdkwimp6).HasPrecision(12, 8).HasColumnName("mdkw_imp6");
            entity.Property(e => e.Mdkwimp6ts).HasColumnName("mdkw_imp6ts");
            entity.Property(e => e.Mdkwimp7).HasPrecision(12, 8).HasColumnName("mdkw_imp7");
            entity.Property(e => e.Mdkwimp7ts).HasColumnName("mdkw_imp7ts");
            entity.Property(e => e.Mdkwimp8).HasPrecision(12, 8).HasColumnName("mdkw_imp8");
            entity.Property(e => e.Mdkwimp8ts).HasColumnName("mdkw_imp8ts");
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

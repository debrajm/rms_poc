using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class MeterReadingArchivalConfiguration : IEntityTypeConfiguration<MeterreadingArchival>
    {
        public void Configure(EntityTypeBuilder<MeterreadingArchival> entity)
        {
            entity.HasKey(e => e.Meterreadingid).HasName("meterreadingarchival_pkey");

            entity.ToTable("meter_reading_archival", "trans");

            entity.Property(e => e.Meterreadingid)
                .UseIdentityAlwaysColumn()
                .HasColumnName("meter_reading_id");
            entity.Property(e => e.Avgmeterreading).HasColumnName("avg_meter_reading");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_on");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.Kvahvalueapparentpwr)
                .HasPrecision(8, 3)
                .HasColumnName("kvah_value_apparent_pwr");
            entity.Property(e => e.Kwhvalueactualpwr)
                .HasPrecision(8, 3)
                .HasColumnName("kwh_value_actual_pwr");
            entity.Property(e => e.Mdkva)
                .HasPrecision(8, 3)
                .HasColumnName("mdkva");
            entity.Property(e => e.Mdkvats).HasColumnName("mdkvats");
            entity.Property(e => e.Mdkw)
                .HasPrecision(8, 3)
                .HasColumnName("mdkw");
            entity.Property(e => e.Mdkwts).HasColumnName("mdkwts");
            entity.Property(e => e.Meterconsumeunits).HasColumnName("meter_consume_units");
            entity.Property(e => e.Metercurrentreadingddate).HasColumnName("meter_current_reading_ddate");
            entity.Property(e => e.Metercurrreading).HasColumnName("meter_curr_reading");
            entity.Property(e => e.Meterid).HasColumnName("meter_id");
            entity.Property(e => e.Meterpastreading).HasColumnName("meter_past_reading");
            entity.Property(e => e.Meterpastreadingdate).HasColumnName("meter_past_reading_date");
            entity.Property(e => e.Meterphasetype).HasColumnName("meter_phase_type");
            entity.Property(e => e.Meterreadingmonth).HasColumnName("meter_reading_month");
            entity.Property(e => e.Meterreadingprocessdate).HasColumnName("meter_reading_process_date");
            entity.Property(e => e.Meterreadingyear).HasColumnName("meter_reading_year");
            entity.Property(e => e.Powerfactorrefvalue)
                .HasPrecision(8, 3)
                .HasColumnName("power_factor_ref_value");
            entity.Property(e => e.Pwrondur).HasColumnName("pwrondur");
            entity.Property(e => e.Reliabilityindex)
                .HasPrecision(8, 3)
                .HasColumnName("reliability_index");
            entity.Property(e => e.Rkvah)
                .HasPrecision(8, 3)
                .HasColumnName("rkvah");
            entity.Property(e => e.Status)
                .HasColumnType("character varying")
                .HasColumnName("status");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.Validationstatus).HasColumnName("validation_status");
            entity.Property(e => e.IsAccept).HasColumnName("is_accept");
            entity.Property(e => e.IsModification).HasColumnName("is_modification");
            entity.Property(e => e.IsAssessment).HasColumnName("is_assessment");
            entity.Property(e => e.ValidationDate).HasColumnName("validation_date");
            entity.Property(e => e.Kwhimp1).HasPrecision(8, 3).HasColumnName("kwh_imp1");
            entity.Property(e => e.Kwhimp2).HasPrecision(8, 3).HasColumnName("kwh_imp2");
            entity.Property(e => e.Kwhimp3).HasPrecision(8, 3).HasColumnName("kwh_imp3");
            entity.Property(e => e.Kwhimp4).HasPrecision(8, 3).HasColumnName("kwh_imp4");
            entity.Property(e => e.Kwhimp5).HasPrecision(8, 3).HasColumnName("kwh_imp5");
            entity.Property(e => e.Kwhimp6).HasPrecision(8, 3).HasColumnName("kwh_imp6");
            entity.Property(e => e.Kwhimp7).HasPrecision(8, 3).HasColumnName("kwh_imp7");
            entity.Property(e => e.Kwhimp8).HasPrecision(8, 3).HasColumnName("kwh_imp8");
            entity.Property(e => e.Prvkvahimp).HasPrecision(8, 3).HasColumnName("prvkvah_imp");
            entity.Property(e => e.Kvahimp).HasPrecision(8, 3).HasColumnName("kvah_imp");
            entity.Property(e => e.Kvahimp1).HasPrecision(8, 3).HasColumnName("kvah_imp1");
            entity.Property(e => e.Kvahimp2).HasPrecision(8, 3).HasColumnName("kvah_imp2");
            entity.Property(e => e.Kvahimp3).HasPrecision(8, 3).HasColumnName("kvah_imp3");
            entity.Property(e => e.Kvahimp4).HasPrecision(8, 3).HasColumnName("kvah_imp4");
            entity.Property(e => e.Kvahimp5).HasPrecision(8, 3).HasColumnName("kvah_imp5");
            entity.Property(e => e.Kvahimp6).HasPrecision(8, 3).HasColumnName("kvah_imp6");
            entity.Property(e => e.Kvahimp7).HasPrecision(8, 3).HasColumnName("kvah_imp7");
            entity.Property(e => e.Kvahimp8).HasPrecision(8, 3).HasColumnName("kvah_imp8");
            entity.Property(e => e.pf).HasPrecision(12, 10).HasColumnName("pf");
            entity.Property(e => e.cf).HasPrecision(12, 10).HasDefaultValue(1).HasColumnName("cf");
            entity.Property(e => e.Servicetype).HasColumnType("text").HasColumnName("service_type");
            entity.Property(e => e.Minthresholdlimit).HasColumnName("min_threshold_limit");
            entity.Property(e => e.Maxthresholdlimit).HasColumnName("max_threshold_limit");
            entity.Property(e => e.ValidationMessage).HasColumnName("validation_message");
            entity.Property(e => e.IsCancelled).HasColumnName("is_cancelled");
            entity.Property(e => e.CancelledBy).HasColumnName("cancelled_by");
            entity.Property(e => e.CancelReason).HasColumnName("cancel_reason");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Finyeardetailid).HasColumnName("finyear_detail_id");
            entity.Property(e => e.Finyearid).HasColumnName("finyear_id");
            entity.Property(e => e.CancelReasonId).HasColumnName("cancel_reason_id");
        }
    }
}

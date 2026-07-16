using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class HolidayCalendarConfiguration : IEntityTypeConfiguration<Holidaycalendar>
    {
        public void Configure(EntityTypeBuilder<Holidaycalendar> entity)
        {
            entity.HasKey(e => e.Holidaycalendarid).HasName("holidaycalendar_pkey");

            entity.ToTable("holiday_calendar", "master");

            entity.Property(e => e.Holidaycalendarid).UseIdentityAlwaysColumn().HasColumnName("holiday_calendar_id");
            entity.Property(e => e.Holidaycalendaraltid).HasColumnName("holiday_calendar_alt_id");
            entity.Property(e => e.Holidaycalendardate).HasColumnName("holiday_calendar_date");
            entity.Property(e => e.Holidaycalendarlongdesc).HasMaxLength(250).HasColumnName("holiday_calendar_long_desc");
            entity.Property(e => e.Holidaycalendarmonth).HasColumnName("holiday_calendar_month");
            entity.Property(e => e.Holidaycalendarshortdesc).HasMaxLength(50).HasColumnName("holiday_calendar_short_desc");
            entity.Property(e => e.Holidaycalendarsyscode).HasMaxLength(50).HasColumnName("holiday_calendar_sys_code");
            entity.Property(e => e.Holidaycalendartype).HasColumnName("holiday_calendar_type");
            entity.Property(e => e.Holidaycalendaryear).HasColumnName("holiday_calendar_year");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Service).WithMany(p => p.Holidaycalendars)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("holidaycalendar_serviceid_fkey");
        }
    }
}

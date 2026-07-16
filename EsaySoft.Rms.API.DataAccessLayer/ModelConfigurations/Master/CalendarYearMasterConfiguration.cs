using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    internal class CalendarYearMasterConfiguration : IEntityTypeConfiguration<Calendaryearmaster>
    {
        public void Configure(EntityTypeBuilder<Calendaryearmaster> entity)
        {
            entity.HasKey(e => e.Id).HasName("calendaryearmaster_pkey");

            entity.ToTable("calendar_year_master", "master");

            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("id");
            entity.Property(e => e.Calendaryeardescription).HasMaxLength(50).HasColumnName("calendar_year_description");
            entity.Property(e => e.Endmonth).HasMaxLength(25).HasColumnName("end_month");
            entity.Property(e => e.Startmonth).HasMaxLength(25).HasColumnName("start_month");

            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}


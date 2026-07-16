using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class ApplicationStatusConfiguration : IEntityTypeConfiguration<ApplicationStatus>
    {
        public void Configure(EntityTypeBuilder<ApplicationStatus> entity)
        {
            entity.HasKey(e => e.ApplicationStatusId).HasName("pk_applicationstatus");

            entity.ToTable("application_status", "ncms");

            entity.Property(e => e.ApplicationStatusId).UseIdentityAlwaysColumn()
                .HasColumnName("application_status_id");

            entity.Property(e => e.ApplicationId).HasColumnName("application_id");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Remarks).HasColumnName("remarks");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");

            entity.Ignore(e => e.IsActive);
            entity.Ignore(e => e.IsDeleted);
            entity.Ignore(e => e.Updatedby);
            entity.Ignore(e => e.UpdatedOn);

            entity.HasOne(a => a.Application)
                .WithMany(s => s.ApplicationStatus)
                .HasForeignKey(s => s.ApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_applicationstatus_applicationid");

        }
    }
}

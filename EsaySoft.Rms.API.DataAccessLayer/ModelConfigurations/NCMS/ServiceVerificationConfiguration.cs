using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class ServiceVerificationConfiguration : IEntityTypeConfiguration<ServiceVerification>
    {
        public void Configure(EntityTypeBuilder<ServiceVerification> entity)
        {
            entity.HasKey(e => e.ServiceVerificationId).HasName("serviceverification_pkey");

            entity.ToTable("t_service_verification", "ncms");

            entity.Property(e => e.ServiceVerificationId).UseIdentityAlwaysColumn()
                .HasColumnName("service_verification_id");

            entity.Property(e => e.ApplicationId).HasColumnName("application_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Remarks).HasColumnName("remarks");

            entity.Property(e => e.ActionBy).HasColumnName("action_by");
            entity.Property(e => e.ActionDate).HasColumnName("action_date");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");

            entity.Ignore(e => e.IsActive);
            entity.Ignore(e => e.IsDeleted);
            entity.Ignore(e => e.Updatedby);
            entity.Ignore(e => e.UpdatedOn);
        }
    }
}

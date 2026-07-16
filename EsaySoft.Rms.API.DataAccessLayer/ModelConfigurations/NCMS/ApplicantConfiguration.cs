using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class ApplicantConfiguration : IEntityTypeConfiguration<Applicant>
    {
        public void Configure(EntityTypeBuilder<Applicant> entity)
        {

            entity.HasKey(e => e.ApplicantId).HasName("applicant_pkey");

            entity.ToTable("applicant", "ncms");

            entity.Property(e => e.ApplicantId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("applicantid");

            entity.Property(e => e.Salutation).HasColumnName("salutation");

            entity.Property(e => e.ApplicantName).HasMaxLength(100).HasColumnName("applicant_name");
            entity.Property(e => e.Gender).HasMaxLength(20).HasColumnName("gender");
            entity.Property(e => e.MobileNo).HasColumnName("mobileno");
            entity.Property(e => e.AlternateMobileNo).HasColumnName("alternate_mobile_no");
            entity.Property(e => e.Email).HasMaxLength(100).HasColumnName("email");
            entity.Property(e => e.UniqueIDType).HasColumnName("unique_id_type");
            entity.Property(e => e.UniqueIDNumber).HasColumnName("unique_id_number");
            entity.Property(e => e.NearestConsumerId).HasColumnName("nearest_consumer_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

        }
    }

}

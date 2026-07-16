using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class ApplicantAddressConfiguration: IEntityTypeConfiguration<ApplicantAddress>
    {
        public void Configure(EntityTypeBuilder<ApplicantAddress> entity)
        {
            entity.HasKey(e => e.AddressId).HasName("applicantaddress_pkey");

            entity.ToTable("applicant_address", "ncms");

            entity.Property(e => e.AddressId).UseIdentityAlwaysColumn().HasColumnName("address_id");
            entity.Property(e => e.ApplicantId).HasColumnName("applicant_id");
            entity.Property(e => e.AddressLine1).HasColumnName("address_line1").HasMaxLength(200);
            entity.Property(e => e.AddressLine2).HasColumnName("address_line2").HasMaxLength(200);
            entity.Property(e => e.District).HasColumnName("district").HasMaxLength(100);
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.StateId).HasColumnName("state_id");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.PinCode).HasColumnName("pincode");
            entity.Property(e => e.Latitude).HasColumnName("latitude");
            entity.Property(e => e.Longitude).HasColumnName("longitude");
            entity.Property(e => e.SameAsPrimary).HasColumnName("same_as_primary");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");

            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.AddressTypeId).HasColumnName("address_type_id");
            entity.HasOne(e => e.Applicant)
                .WithMany(d => d.ApplicantAddresses)
                .HasForeignKey(e => e.ApplicantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_applicantaddress_applicantid");
        }
    }
}

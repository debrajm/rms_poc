using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    internal class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> entity)
        {
            entity.HasKey(e => e.PersonId).HasName("person_pkey");

            entity.ToTable("person", "master");

            entity.Property(e => e.PersonId).UseIdentityAlwaysColumn().HasColumnName("person_id");

            entity.Property(e => e.Salutation).HasColumnName("salutation");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.GuardianName).HasColumnName("guardian_name");
            entity.Property(e => e.HouseNo).HasColumnName("house_no");
            entity.Property(e => e.AddressLine1).HasColumnName("address_line1");
            entity.Property(e => e.AddressLine2).HasColumnName("address_line2");
            entity.Property(e => e.Landmark).HasColumnName("landmark");
            entity.Property(e => e.PostalCode).HasColumnName("postal_code");
            entity.Property(e => e.TownVillage).HasColumnName("town_village");
            entity.Property(e => e.District).HasColumnName("district");
            entity.Property(e => e.StateName).HasColumnName("state");
            entity.Property(e => e.CountryName).HasColumnName("country");
            entity.Property(e => e.FullAddress).HasColumnName("full_address");
            entity.Property(e => e.MobileNo).HasColumnName("mobile_no");
            entity.Property(e => e.AlternateMobileNo).HasColumnName("alternate_mobile_no");
            entity.Property(e => e.PhoneNo).HasColumnName("phone_no");
            entity.Property(e => e.EmailId).HasColumnName("email_id");
            entity.Property(e => e.AlternateEmailId).HasColumnName("alternat_eemail_id");
            entity.Property(e => e.StreetId).HasColumnName("street_id");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.StateId).HasColumnName("state_id");
            entity.Property(e => e.CountryId).HasColumnName("country_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Street).WithMany(p => p.Persons)
                .HasForeignKey(d => d.StreetId)
                .HasConstraintName("fk_person_street");

            entity.HasOne(d => d.City).WithMany(p => p.Persons)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("fk_person_city");

            entity.HasOne(d => d.State).WithMany(p => p.Persons)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("fk_person_state");

            entity.HasOne(d => d.Country).WithMany(p => p.Persons)
                .HasForeignKey(d => d.CountryId)
                .HasConstraintName("fk_person_country");
        }
    }
}

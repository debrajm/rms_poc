using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> entity)
        {
            entity.HasKey(e => e.CompanyId).HasName("company_pkey");

            entity.ToTable("company", "master");

            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.CompanySysCode).HasMaxLength(50).HasColumnName("company_sys_code");
            entity.Property(e => e.CompanyName).HasMaxLength(250).HasColumnName("company_name");
            entity.Property(e => e.CompanyAddress1).HasColumnName("company_address1");
            entity.Property(e => e.CompanyAddress2).HasColumnName("company_address2");
            entity.Property(e => e.CompanyDistrict).HasColumnName("company_district");
            entity.Property(e => e.CompanyCity).HasMaxLength(100).HasColumnName("company_city");
            entity.Property(e => e.CompanyState).HasMaxLength(100).HasColumnName("company_state");
            entity.Property(e => e.CompanyCountry).HasMaxLength(100).HasColumnName("company_country");
            entity.Property(e => e.CompanyPincode).HasMaxLength(10).HasColumnType("character varying").HasColumnName("company_pincode");
            entity.Property(e => e.CompanyContactPerson).HasColumnType("character varying").HasColumnName("company_contact_person");
            entity.Property(e => e.CompanyEmail).HasColumnType("character varying").HasColumnName("company_email");
            entity.Property(e => e.CompanyPhoneNo).HasColumnType("character varying").HasColumnName("company_phoneno");
            entity.Property(e => e.CompanyWebsite).HasColumnType("character varying").HasColumnName("company_website");
            entity.Property(e => e.CompanyLinkedin).HasColumnType("character varying").HasColumnName("company_linkedin");
            entity.Property(e => e.CompanyTwitter).HasColumnType("character varying").HasColumnName("company_twitter");
            entity.Property(e => e.CompanyTollNo).HasColumnName("company_tollno");
            entity.Property(e => e.CompanyPAN).HasColumnType("character varying").HasColumnName("company_pan");
            entity.Property(e => e.CompanyHSN).HasColumnName("company_hsn");
            entity.Property(e => e.CompanyGSTN).HasColumnName("company_gstn");
            entity.Property(e => e.CompanyVAT).HasColumnName("company_vat");
            entity.Property(e => e.CompanyLogo).HasColumnName("company_logo");

            entity.Property(e => e.LanguageCode).HasMaxLength(10).HasColumnName("language_code").HasDefaultValue("EN");
            entity.Property(e => e.IsAvgBill).HasDefaultValue(false).HasColumnName("is_avg_bill");
            entity.Property(e => e.MinPaymentAmount).HasColumnName("min_payment_amount");
            entity.Property(e => e.CurrencyId).HasColumnName("currency_id").HasDefaultValue(1);
            entity.Property(e => e.DateFormat).HasMaxLength(25).HasColumnName("date_format").HasDefaultValue("yyyy/MM/dd");
            entity.Property(e => e.WeeklyOffDay).HasColumnName("weekly_off_day").HasDefaultValue(917);
            entity.Property(e => e.WeeklyOtherOffDay).HasColumnName("weekly_other_off_day");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Currency).WithMany(p => p.Companies)
                   .HasForeignKey(e => e.CurrencyId)
                   .HasConstraintName("company_currency_id_fkey");
        }
    }
}
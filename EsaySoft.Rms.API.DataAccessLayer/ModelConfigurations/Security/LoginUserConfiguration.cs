using EsaySoft.Rms.API.DataAccessLayer.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Security
{
    public class LoginUserConfiguration : IEntityTypeConfiguration<LoginUser>
    {
        public void Configure(EntityTypeBuilder<LoginUser> entity)
        {
            entity.HasKey(e => e.UserId).HasName("loginuser_pkey");

            entity.ToTable("login_user", "security");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.HasIndex(entity => entity.UserId).IsUnique().HasDatabaseName("loginuser_userid_ukkey");
            entity.Property(e => e.UserName).HasMaxLength(250).HasColumnName("user_name").IsRequired(true);
            entity.HasIndex(entity => entity.UserName).IsUnique().HasDatabaseName("loginuser_username_ukkey");
            entity.Property(e => e.Password).HasMaxLength(250).HasColumnName("password").IsRequired(true);
            entity.Property(e => e.FirstName).HasMaxLength(250).HasColumnName("first_name").IsRequired(true);
            entity.Property(e => e.LastName).HasMaxLength(250).HasColumnName("last_name").IsRequired(true);
            entity.Property(e => e.CompanyId).HasColumnName("company_id").IsRequired(false);
            entity.Property(e => e.MobilePhone).HasColumnName("mobile_phone");
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(200);
            entity.Property(e => e.VerificationCode).HasMaxLength(50).HasColumnName("verification_code");
            entity.Property(e => e.VerificationDate).HasColumnName("verification_date");
            entity.Property(e => e.VerificationExpiryDate).HasColumnName("verification_expiry_date");
            entity.Property(e => e.IsSystemUser).HasColumnName("is_system_user").HasDefaultValue(false);
            entity.Property(e => e.IsForcePasswordReset).HasDefaultValue(false).HasColumnName("is_force_password_reset");
            entity.Property(e => e.IsSuperAdmin).HasColumnName("is_superadmin").HasDefaultValue(false);
            entity.Property(e => e.ProfileImage).HasColumnName("profile_image");
            entity.Property(e => e.RefreshToken).HasMaxLength(250).HasColumnName("refresh_token");
            entity.Property(e => e.RefreshTokenExpiryTime).HasColumnName("refresh_token_expiry_time");
            entity.Property(e => e.LanguageCode).HasMaxLength(30).HasColumnName("language_code").HasDefaultValue("EN");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted").HasDefaultValue(false);

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Company).WithMany(p => p.LoginUsers)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("loginuser_companyid_fkey");

           entity.HasIndex(e => e.CompanyId, "idx_login_user_company_id");
        }
    }
}
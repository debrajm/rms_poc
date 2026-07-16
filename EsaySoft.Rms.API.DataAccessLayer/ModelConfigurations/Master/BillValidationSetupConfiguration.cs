using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillValidationSetupConfiguration : IEntityTypeConfiguration<BillValidationSetup>
    {
        public void Configure(EntityTypeBuilder<BillValidationSetup> entity)
        {
            entity.HasKey(e => e.BillValidationTypeId).HasName("billvalidationsetup_pkey");

            entity.ToTable("bill_validation_setup", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("Id");
            entity.Property(e => e.BillValidationTypeId).HasColumnName("bill_validation_type_id").IsRequired(true);
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id").IsRequired(true);
            entity.Property(e => e.Description).HasColumnName("description").IsRequired(false);
            entity.Property(e => e.ValidFrom).HasColumnName("valid_from").IsRequired(true);
            entity.Property(e => e.ValidTo).HasColumnName("valid_to").IsRequired(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.BillValidationType)
                .WithMany(p => p.BillValidationSetups)
                .HasForeignKey(d => d.BillValidationTypeId)
                .HasConstraintName("billvalidationsetup_billvalidationtypeid_fkey");

            entity.HasOne(e => e.Tariffcategory)
                .WithMany(p => p.BillValidationSetups)
                .HasForeignKey(d => d.TariffCategoryId)
                .HasConstraintName("billvalidationsetup_tariffcategoryid_fkey");
        }
    }
}

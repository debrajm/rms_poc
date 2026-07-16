using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillValidationTypeConfiguration : IEntityTypeConfiguration<BillValidationType>
    {
        public void Configure(EntityTypeBuilder<BillValidationType> entity)
        {
            entity.HasKey(e => e.Id).HasName("billvalidationtype_pkey");

            entity.ToTable("bill_validation_type", "master");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.ShortCode).HasColumnName("short_code").IsRequired(true);
            entity.Property(e => e.ShortDescription).HasColumnName("short_description").IsRequired(true);
            entity.Property(e => e.LongDescription).HasColumnName("long_description");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class IntegrationAPIDetailConfiguration : IEntityTypeConfiguration<IntegrationAPIDetail>
    {
        public void Configure(EntityTypeBuilder<IntegrationAPIDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_integration_api_detail");

            entity.ToTable("integration_api_detail", "master");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IntegrationCode).HasMaxLength(50).IsRequired().HasColumnName("integration_code");
            entity.Property(e => e.IntegrationDescription).HasMaxLength(250).IsRequired().HasColumnName("integration_description");
            entity.Property(e => e.APIUrl).HasMaxLength(500).IsRequired().HasColumnName("api_url");
            entity.Property(e => e.APIType).HasMaxLength(20).IsRequired().HasColumnName("api_type");
            entity.Property(e => e.APIVersion).HasMaxLength(20).IsRequired().HasColumnName("api_version");
            entity.Property(e => e.APIParameters).HasMaxLength(2000).HasColumnName("api_parameters");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

        }
    }
}

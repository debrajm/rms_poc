using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ProcessiTypeConfiguration : IEntityTypeConfiguration<Processtype>
    {
        public void Configure(EntityTypeBuilder<Processtype> entity)
        {
            entity.HasKey(e => e.Id).HasName("processtype_pkey");

            entity.ToTable("process_type", "master");

            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("id");
            entity.Property(e => e.Processdescription).HasMaxLength(200).HasColumnName("process_description");

            entity.Property(e => e.ApiName).HasMaxLength(250).HasColumnName("api_name");

            entity.Property(e => e.ApiType).HasMaxLength(50).HasColumnName("api_type");

            entity.Property(e => e.ApiParameters).HasMaxLength(500).HasColumnName("api_parameters");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

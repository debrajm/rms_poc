using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TODSetupConfigConfiguration : IEntityTypeConfiguration<TODSetup>
    {
        public void Configure(EntityTypeBuilder<TODSetup> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_tod_setup");
            entity.ToTable("tod_setup", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.TODSysCode).HasColumnName("tod_sys_code");
            entity.Property(e => e.TODShortDesc).HasColumnName("tod_short_desc");
            entity.Property(e => e.TODLongDesc).HasColumnName("tod_long_desc");
            entity.Property(e => e.SequenceNo).HasColumnName("sequence_no");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConfigKeyMasterConfiguration : IEntityTypeConfiguration<ConfigKeyMaster>
    {
        public void Configure(EntityTypeBuilder<ConfigKeyMaster> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_config_key_master");

            entity.ToTable("config_key_master", "master");

            entity.Property(e => e.Id).ValueGeneratedNever().HasColumnName("id");
            entity.Property(e => e.GroupName).IsRequired().HasMaxLength(100).HasColumnName("group_name");
            entity.Property(e => e.GroupSequenceNo).HasColumnName("group_sequence_no");
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100).HasColumnName("key");
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(250).HasColumnName("display_name");
            entity.Property(e => e.Description).HasMaxLength(2000).HasColumnName("description");
            entity.Property(e => e.ControlTypeId).HasColumnName("control_type_id");
            entity.Property(e => e.DataTypeId).HasColumnName("data_type_id");
            entity.Property(e => e.IsRequired).HasDefaultValue(false).HasColumnName("is_required");
            entity.Property(e => e.IsReadOnly).HasDefaultValue(false).HasColumnName("is_read_only");
            entity.Property(e => e.SequenceNo).HasColumnName("sequence_no");
            entity.Property(e => e.DefaultValue).HasMaxLength(2000).HasColumnName("default_value");
            entity.Property(e => e.OptionsJson).HasColumnName("options_json");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasIndex(e => e.Key).IsUnique().HasDatabaseName("uq_config_key_master_key");
        }
    }
}
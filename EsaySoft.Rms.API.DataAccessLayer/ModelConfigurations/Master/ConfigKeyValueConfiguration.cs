using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConfigKeyValueConfiguration : IEntityTypeConfiguration<ConfigKeyValue>
    {
        public void Configure(EntityTypeBuilder<ConfigKeyValue> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_config_key_value");

            entity.ToTable("config_key_value", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.CompanyId).HasColumnName("company_id");
            entity.Property(e => e.ConfigKeyId).HasColumnName("config_key_id");
            entity.Property(e => e.Value).HasMaxLength(2000).HasColumnName("value");
            entity.Property(e => e.EffectiveFrom).HasColumnName("effective_from");
            entity.Property(e => e.EffectiveTo).HasColumnName("effective_to");
            entity.Property(e => e.Remarks).HasMaxLength(2000).HasColumnName("remarks");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Company)
                .WithMany(p => p.ConfigKeyValues)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("fk_config_key_value_company");

            entity.HasOne(d => d.ConfigKeyMaster)
                .WithMany(p => p.ConfigKeyValues)
                .HasForeignKey(d => d.ConfigKeyId)
                .HasConstraintName("fk_config_key_value_config_key_master");

            entity.HasIndex(e => new { e.CompanyId, e.ConfigKeyId, e.EffectiveFrom, e.EffectiveTo }).HasDatabaseName("idx_config_key_value_company_config_key_effective");

        }
    }
}
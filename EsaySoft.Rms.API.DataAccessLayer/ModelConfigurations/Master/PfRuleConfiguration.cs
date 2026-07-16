using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class PfRuleConfiguration : IEntityTypeConfiguration<Pfrule>
    {
        public void Configure(EntityTypeBuilder<Pfrule> entity)
        {
            entity.HasKey(e => e.Pfruleid).HasName("pfrule_pkey");

            entity.ToTable("pf_rule", "master");

            entity.Property(e => e.Pfruleid).UseIdentityAlwaysColumn().HasColumnName("pf_rule_id");
            entity.Property(e => e.Pfrulealtid).HasColumnName("pf_rule_alt_id");
            entity.Property(e => e.Pfruleflatprice).HasPrecision(8, 3).HasColumnName("pf_rule_flat_price");
            entity.Property(e => e.Pfrulelongdesc).HasMaxLength(250).HasColumnName("pf_rule_longdesc");
            entity.Property(e => e.Pfrulemaxval).HasPrecision(8, 3).HasColumnName("pf_rule_max_val");
            entity.Property(e => e.Pfruleminval).HasPrecision(8, 3).HasColumnName("pf_rule_min_val");
            entity.Property(e => e.Pfruleshortdesc).HasMaxLength(50).HasColumnName("pf_rule_short_desc");
            entity.Property(e => e.Pfrulesyscode).HasMaxLength(50).HasColumnName("pf_rule_sys_code");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariff_category_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

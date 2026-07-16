using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class LedgerConfiguration : IEntityTypeConfiguration<Ledger>
    {
        public void Configure(EntityTypeBuilder<Ledger> entity)
        {
            entity.HasKey(e => e.Ledgerid).HasName("ledger_pkey");

            entity.ToTable("ledger", "master");

            entity.Property(e => e.Ledgerid).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("ledger_id");
            entity.Property(e => e.Ledgeraltid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("ledger_alt_id");
            entity.Property(e => e.Ledgerlongdesc).HasMaxLength(250).HasColumnName("ledger_long_desc");
            entity.Property(e => e.Ledgershortdesc).HasMaxLength(50).HasColumnName("ledger_short_desc");
            entity.Property(e => e.Ledgersyscode).HasMaxLength(50).HasColumnName("ledger_sys_code");
            entity.Property(e => e.Ledgerparentid).HasColumnName("ledger_parent_id");
            entity.Property(e => e.Isgeneralledger).HasDefaultValue(true).HasColumnName("Is_general_ledger");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

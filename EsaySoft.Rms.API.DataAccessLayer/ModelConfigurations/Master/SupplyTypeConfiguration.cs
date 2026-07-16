using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class SupplyTypeConfiguration : IEntityTypeConfiguration<Supplytype>
    {
        public void Configure(EntityTypeBuilder<Supplytype> entity)
        {
            entity.HasKey(e => e.Supplytypeid).HasName("pk_supplytype");

            entity.ToTable("supply_type", "master");

            entity.Property(e => e.Supplytypeid).UseIdentityAlwaysColumn().HasColumnName("supply_type_id");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Supplytypealtid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("supply_type_altid");
            entity.Property(e => e.Supplytypelongdesc).HasMaxLength(250).HasColumnName("supply_type_long_desc");
            entity.Property(e => e.Supplytypeshortdesc).HasMaxLength(50).HasColumnName("supply_type_short_desc");
            entity.Property(e => e.Supplytypesyscode).HasMaxLength(50).HasColumnName("supply_type_syscode"); 
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Service).WithMany(p => p.Supplytypes)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("supplytype_serviceid_fkey");
        }
    }
}

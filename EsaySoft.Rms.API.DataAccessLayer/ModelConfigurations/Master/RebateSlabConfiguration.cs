using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class RebateSlabConfiguration : IEntityTypeConfiguration<RebateSlab>
    {
        public void Configure(EntityTypeBuilder<RebateSlab> entity)
        {
            entity.HasKey(e => e.RebateSlabId).HasName("pk_rebateslab");

            entity.ToTable("rebate_slab", "master");

            entity.Property(e => e.RebateSlabId).UseIdentityAlwaysColumn().HasColumnName("rebate_slab_id");
            entity.Property(e => e.RebateId).HasColumnName("rebate_id");
            entity.Property(e => e.SlabCode).HasMaxLength(50).HasColumnName("slab_code");
            entity.Property(e => e.SlabName).HasMaxLength(250).HasColumnName("slab_name");
            entity.Property(e => e.SlabFrom).HasColumnName("slab_from");

            entity.Property(e => e.SlabUpTo).HasColumnName("slab_upto");
            entity.Property(e => e.SlabValue).HasColumnName("slab_value");
            entity.Property(e => e.SlabCalculationType).HasColumnName("slab_calculation_type");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Rebate)
                  .WithMany(p => p.RebateSlabs)
                  .HasForeignKey(d => d.RebateId)
                  .HasConstraintName("fk_rebateslab_rebate");

        }
    }
}
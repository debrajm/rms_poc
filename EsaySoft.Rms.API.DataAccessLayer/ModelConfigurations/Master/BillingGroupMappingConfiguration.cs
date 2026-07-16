using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillingGroupMappingConfiguration : IEntityTypeConfiguration<BillingGroupMapping>
    {
        public void Configure(EntityTypeBuilder<BillingGroupMapping> entity)
        {
            entity.HasKey(e => e.Billinggroupmappingid).HasName("billinggroupmapping_pkey");

            entity.ToTable("billing_group_mapping", "master");

            entity.Property(e => e.Billinggroupmappingid).UseIdentityAlwaysColumn().HasIdentityOptions(null, null, null, 2147483647L, null, null).HasColumnName("billing_group_mapping_id");

            entity.Property(e => e.Billinggroupid).HasColumnName("billing_group_id");
            entity.Property(e => e.Adminhierarchyid).HasColumnName("admin_hierarchy_id");
            entity.Property(e => e.ParentAdminhierarchyid).HasColumnName("parent_admin_hierarchy_id");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.Property(e => e.Supplytypeid).HasColumnName("supplytypeid");

            entity.HasOne(d => d.Billinggroup)
                .WithMany(p => p.BillingGroupMappings)
                .HasForeignKey(d => d.Billinggroupid)
                .HasConstraintName("billinggroupmapping_billinggroupid_fkey");

            entity.HasOne(d => d.Adminhierarchy)
                .WithMany(p => p.BillingGroupMappings)
                .HasForeignKey(d => d.Adminhierarchyid)
                .HasConstraintName("billinggroupmapping_adminhierarchyid_fkey");

            entity.HasOne(d => d.ParentAdminhierarchy)
                .WithMany(p => p.ParentBillingGroupMappings)
                .HasForeignKey(d => d.ParentAdminhierarchyid)
                .HasConstraintName("billinggroupmapping_parentadminhierarchyid_fkey");
        }
    }
}

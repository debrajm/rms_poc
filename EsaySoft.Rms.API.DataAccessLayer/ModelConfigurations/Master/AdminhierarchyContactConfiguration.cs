using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    internal class AdminhierarchyContactConfiguration : IEntityTypeConfiguration<AdminhierarchyContact>
    {
        public void Configure(EntityTypeBuilder<AdminhierarchyContact> entity)
        {
            entity.HasKey(e => e.AdminhierarchyContactId).HasName("AdminhierarchyContact_pkey");

            entity.ToTable("admin_hierarchy_contact", "master");

            entity.Property(e => e.AdminhierarchyContactId).UseIdentityAlwaysColumn().HasColumnName("admin_hierarchy_contact_id");
            entity.Property(e => e.Adminhierarchyid).HasColumnName("admin_hierarchy_id").IsRequired(true);

            entity.Property(e => e.ContactPersonName).HasMaxLength(250).HasColumnName("contact_person_name");
            entity.Property(e => e.ContactPersonDesignation).HasMaxLength(250).HasColumnName("contact_person_designation");
            entity.Property(e => e.ContactPersonEmail).HasColumnName("contact_person_email");
            entity.Property(e => e.ContactPersonPhone).HasColumnName("contact_person_phone");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Adminhierarchy).WithMany(p => p.AdminhierarchyContacts)
                .HasForeignKey(d => d.Adminhierarchyid)
                .HasConstraintName("adminhierarchycontact_adminhyerarchy_fkey");
        }
    }
}

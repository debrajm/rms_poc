using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> entity)
        {
            entity.HasKey(e => e.Serviceid).HasName("service_pkey");

            entity.ToTable("service", "master");

            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Companyid).HasColumnName("company_id");
            entity.Property(e => e.Servicealtid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("service_altid");
            entity.Property(e => e.Servicecontactperson).HasColumnType("character varying").HasColumnName("service_contact_person");
            entity.Property(e => e.Servicecontactpersonemail).HasColumnType("character varying").HasColumnName("service_contact_person_email");
            entity.Property(e => e.Servicecontactpersonphoneno).HasColumnType("character varying").HasColumnName("service_contact_person_phoneno");
            entity.Property(e => e.Serviceinstallationdate).HasColumnName("service_install_ation_date");
            entity.Property(e => e.Servicelongdesc).HasMaxLength(250).HasColumnName("service_long_desc");
            entity.Property(e => e.Serviceshortdesc).HasMaxLength(50).HasColumnName("service_short_desc");
            entity.Property(e => e.Servicesyscode).HasMaxLength(50).HasColumnName("service_sys_code");
            entity.Property(e => e.Utilityid).HasColumnName("utility_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Company).WithMany(p => p.Services)
                .HasForeignKey(d => d.Companyid)
                .HasConstraintName("service_companyaltid_fkey");

            entity.HasOne(d => d.Utility).WithMany(p => p.Services)
                .HasForeignKey(d => d.Utilityid)
                .HasConstraintName("service_utilityaltid_fkey");
        }
    }
}

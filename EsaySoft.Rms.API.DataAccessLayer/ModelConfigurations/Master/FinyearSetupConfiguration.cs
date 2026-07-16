using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class FinyearSetupConfiguration : IEntityTypeConfiguration<FinyearSetup>
    {
        public void Configure(EntityTypeBuilder<FinyearSetup> entity)
        {
            entity.HasKey(e => e.Id).HasName("finyearsetup_pkey");

            entity.ToTable("finyear_setup", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Companyid).HasColumnName("company_id");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Startmonth).HasColumnName("start_month");
            entity.Property(e => e.Endmonth).HasColumnName("end_month");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        }
    }
}

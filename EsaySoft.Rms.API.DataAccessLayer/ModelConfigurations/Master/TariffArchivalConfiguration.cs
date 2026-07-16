using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class TariffArchivalConfiguration : IEntityTypeConfiguration<Tariffarchival>
    {
        public void Configure(EntityTypeBuilder<Tariffarchival> entity)
        {
            entity.HasKey(e => e.Tariffarchivalid).HasName("tariffarchival_pkey");

            entity.ToTable("tariff_archival", "master");

            entity.Property(e => e.Tariffarchivalid).UseIdentityAlwaysColumn().HasColumnName("tariff_archival_id");
            entity.Property(e => e.Enddate).HasColumnName("end_date");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.Startdate).HasColumnName("start_date");
            entity.Property(e => e.Tariffararchivalaltid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("tariff_ararchival_altid");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ProcessingCycleConfiguration : IEntityTypeConfiguration<Processingcycle>
    {
        public void Configure(EntityTypeBuilder<Processingcycle> entity)
        {
            entity.HasKey(e => e.Id).HasName("processingcycle_pkey");

            entity.ToTable("processing_cycle", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Processingcyclealtid).HasDefaultValueSql("uuid_generate_v4()").HasColumnName("processing_cycle_altid");
            entity.Property(e => e.Processingcycledate).HasColumnName("processing_cycle_date");
            entity.Property(e => e.Processingcycledatecutoff).HasColumnName("processing_cycle_date_cutoff");
            entity.Property(e => e.Processingcycleid).HasColumnName("processing_cycle_id");
            entity.Property(e => e.Processingcyclelongdesc).HasColumnName("processing_cycle_long_desc");
            entity.Property(e => e.Processingcycleshortdesc).HasColumnName("processing_cycle_short_desc");
            entity.Property(e => e.Processingcyclesyscode).HasColumnName("processing_cycle_sys_code");
            entity.Property(e => e.Readingcutoffdateoffset).HasColumnName("reading_cutoff_date_offset");
            entity.Property(e => e.Readingdateoffset).HasColumnName("reading_date_offset");
            entity.Property(e => e.Serviceid).HasColumnName("service_id");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Service).WithMany(p => p.Processingcycles)
                .HasForeignKey(d => d.Serviceid)
                .HasConstraintName("processingcycle_serviceid_fkey");
        }
    }
}

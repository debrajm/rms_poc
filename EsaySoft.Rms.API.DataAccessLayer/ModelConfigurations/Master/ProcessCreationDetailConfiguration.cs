using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ProcessCreationDetailConfiguration : IEntityTypeConfiguration<Processcreationdetail>
    {
        public void Configure(EntityTypeBuilder<Processcreationdetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("processcreationdetail_pkey");

            entity.ToTable("process_creation_details", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Processcreationid).HasColumnName("process_creation_id");
            entity.Property(e => e.Processdetailname).HasMaxLength(150).HasColumnName("process_detail_name");
            entity.Property(e => e.Startdate).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("start_date");
            entity.Property(e => e.Starttime).HasColumnName("start_time");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.Finyeardetailid).HasColumnName("finyear_detail_id");

            entity.HasOne(d => d.Processcreation).WithMany(p => p.Processcreationdetails)
                .HasForeignKey(d => d.Processcreationid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("processcreationdetail_processcreation_fkey");
        }
    }
}

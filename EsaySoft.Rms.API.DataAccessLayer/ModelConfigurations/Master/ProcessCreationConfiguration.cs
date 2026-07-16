using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ProcessCreationConfiguration : IEntityTypeConfiguration<Processcreation>
    {
        public void Configure(EntityTypeBuilder<Processcreation> entity)
        {
            entity.HasKey(e => e.Id).HasName("processcreation_pkey");

            entity.ToTable("process_creation", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Billgroupid).HasColumnName("bill_groupid");
            entity.Property(e => e.Processname).HasMaxLength(150).HasColumnName("process_name");
            entity.Property(e => e.Processtypeid).HasColumnName("process_type_id").HasDefaultValue(1);
            entity.Property(e => e.Startdayofmonth).HasColumnName("start_day_of_month");
            entity.Property(e => e.Starttime).HasColumnName("start_time");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");

            entity.Property(e => e.StartDay).HasColumnName("start_day").HasDefaultValue(1);
            entity.Property(e => e.Startdayofffset).HasColumnName("start_day_offfset").HasDefaultValue(1);
            entity.Property(e => e.Cutoffday).HasColumnName("cutoff_day").HasDefaultValue(1);
            entity.Property(e => e.Enddayoffset).HasColumnName("endday_offset").HasDefaultValue(1);
            entity.Property(e => e.RunTillEndOffset).HasColumnName("run_till_end_offset").HasDefaultValue(true);
            entity.Property(e => e.IsAutomated).HasColumnName("is_automated").HasDefaultValue(false);
            entity.Property(e => e.Finyearid).HasColumnName("finyear_id");
            entity.Property(e => e.Finyeardetailid).HasColumnName("finyear_detail_id");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Processtype).WithMany(p => p.Processcreations)
                .HasForeignKey(d => d.Processtypeid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("processcreation_processtypeid_fkey");
        }
    }
}

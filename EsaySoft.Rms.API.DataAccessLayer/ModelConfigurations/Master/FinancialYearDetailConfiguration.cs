using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class FinancialYearDetailConfiguration : IEntityTypeConfiguration<FinancialYearDetail>
    {
        public void Configure(EntityTypeBuilder<FinancialYearDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("financialyeardetail_pkey");

            entity.ToTable("financial_year_detail", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.Finyearid).HasColumnName("finyear_id");
            entity.Property(e => e.Monthname).HasColumnName("month_name");
            entity.Property(e => e.Monthcode).HasColumnName("month_code");
            entity.Property(e => e.Monthno).HasColumnName("month_no");
            entity.Property(e => e.Startdate).HasColumnName("start_date");
            entity.Property(e => e.Enddate).HasColumnName("end_date");
            entity.Property(e => e.IsProcessed).HasDefaultValue(false).HasColumnName("is_processed");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.HasOne(d => d.Financialyear).WithMany(p => p.Financialyeardetails)
               .HasForeignKey(d => d.Finyearid)
               .HasConstraintName("fk_financialyeardetails_financialyear");
        }
    }
}

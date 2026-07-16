using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class ApplicationConfiguration : IEntityTypeConfiguration<Application>
    {
        public void Configure(EntityTypeBuilder<Application> entity)
        {
            entity.HasKey(e => e.ApplicationId).HasName("application_pkey");

            entity.ToTable("application", "ncms");

            entity.Property(e => e.ApplicationId).UseIdentityAlwaysColumn()
                .HasColumnName("application_id");

            entity.Property(e => e.ApplicantId).HasColumnName("applicant_id");
            entity.Property(e => e.ApplicationNumber).HasColumnName("application_number");
            
            entity.Property(e => e.ApplicationDate).HasColumnName("application_date");
            entity.Property(e => e.ApplicationStatusId).HasColumnName("application_status_id");
            entity.Property(e => e.ConnectionTypeId).HasColumnName("connection_type_id");
            entity.Property(e => e.OfficeSelectionId).HasColumnName("office_selection_id");
            entity.Property(e => e.SupplyTypeId).HasColumnName("supply_type_id");
            entity.Property(e => e.PurposeSupplyId).HasColumnName("purpose_supply_id");
            entity.Property(e => e.LoadTypeId).HasColumnName("load_type_id");
            entity.Property(e => e.Phase).HasColumnName("phase");
            entity.Property(e => e.NetMeter).HasColumnName("net_meter");
            entity.Property(e => e.TariffCategoryId).HasColumnName("tariff_category_id");
            
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");
            entity.Property(e => e.ExistingConnectionId).HasColumnName("existing_connection_id");

            entity.HasOne(a => a.Applicant)
                .WithOne(s => s.Application)
                .HasForeignKey<Application>(s => s.ApplicantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_application_applicantid");
        }
    }
}

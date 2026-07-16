using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class FieldInspectionConfiguration : IEntityTypeConfiguration<FieldInspection>
    {
        public void Configure(EntityTypeBuilder<FieldInspection> entity)
        {
            entity.HasKey(e => e.FieldInspecionId).HasName("fieldinspection_pkey");

            entity.ToTable("t_field_inspection", "ncms");

            entity.Property(e => e.FieldInspecionId).UseIdentityAlwaysColumn()
                .HasColumnName("field_inspection_id");

            entity.Property(e => e.ApplicationId).HasColumnName("application_id");                        
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Remarks).HasColumnName("remarks");
            entity.Property(e => e.DocumentId1).HasColumnName("document_id_1");
            entity.Property(e => e.DocumentId2).HasColumnName("document_id_2");
            entity.Property(e => e.DocumentId3).HasColumnName("document_id_3");
            entity.Property(e => e.DocumentId4).HasColumnName("document_id_4");
            entity.Property(e => e.DocumentId5).HasColumnName("document_id_5");

            entity.Property(e => e.ActionBy).HasColumnName("action_by");
            entity.Property(e => e.ActionDate).HasColumnName("action_date");

            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");

            entity.Ignore(e => e.IsActive);
            entity.Ignore(e => e.IsDeleted);
            entity.Ignore(e => e.Updatedby);
            entity.Ignore(e => e.UpdatedOn);
        }

    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BillValidationSetupDetailConfiguration : IEntityTypeConfiguration<BillValidationSetupDetail>
    {
        public void Configure(EntityTypeBuilder<BillValidationSetupDetail> entity)
        {
            entity.HasKey(e => e.Id).HasName("billvalidationsetupdetail_pkey");

            entity.ToTable("bill_validation_setup_detail", "master");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasIdentityOptions(null, null, null, 2147483647L, null, null)
                .HasColumnName("Id");
            entity.Property(e => e.BillValidationSetupId).HasColumnName("bill_validation_setup_id").IsRequired(true);
            entity.Property(e => e.BillValidationTypeDetailId).HasColumnName("bill_validation_type_detail_id").IsRequired(true);
            entity.Property(e => e.Value).HasColumnName("value").IsRequired(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(e => e.BillValidationSetup)
                .WithMany(p => p.BillValidationSetupDetails)
                .HasForeignKey(d => d.BillValidationSetupId)
                .HasConstraintName("billvalidationsetupdetail_billvalidationsetupid_fkey");

            entity.HasOne(e => e.BillValidationTypeDetail)
                .WithMany(p => p.BillValidationSetupDetails)
                .HasForeignKey(d => d.BillValidationTypeDetailId)
                .HasConstraintName("billvalidationsetupdetail_billvalidationtypedetailid_fkey");
        }
    }
}


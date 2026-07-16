using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class BankConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> entity)
        {
            entity.HasKey(e => e.Id).HasName("pkey_bank");

            entity.ToTable("bank", "master");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
            entity.Property(e => e.BankSysCode).IsRequired().HasMaxLength(20).HasColumnName("bank_sys_code");
            entity.Property(e => e.BankName).IsRequired().HasMaxLength(100).HasColumnName("bank_name");
            entity.Property(e => e.IFSCCode).IsRequired().HasMaxLength(20).HasColumnName("ifsc_code");
            entity.Property(e => e.BranchAddress).HasMaxLength(200).HasColumnName("branch_address");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.StateId).HasColumnName("state_id");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.City).WithMany(p => p.Banks)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("fk_bank_city");

            entity.HasOne(d => d.State).WithMany(p => p.Banks)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("fk_bank_state");

            entity.HasIndex(e => e.IFSCCode, "uk_ifsc_code").IsUnique();
        }
    }
}


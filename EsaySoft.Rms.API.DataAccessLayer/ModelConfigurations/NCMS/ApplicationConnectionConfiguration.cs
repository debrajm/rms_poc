using EsaySoft.Rms.API.DataAccessLayer.Models.NCMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.NCMS
{
    public class ApplicationConnectionConfiguration : IEntityTypeConfiguration<ApplicationConnection>
    {
        public void Configure(EntityTypeBuilder<ApplicationConnection> entity)
        {
            //entity.HasKey(e => e.ConnectionId).HasName("applicationconnection_pkey");

            //entity.ToTable("applicationconnection", "master");

            //entity.Property(e => e.ConnectionId).UseIdentityAlwaysColumn().HasColumnName("connectionid");
            //entity.Property(e => e.ApplicationId).HasColumnName("applicationid");
            //entity.Property(e => e.ConnectionTypeId).HasColumnName("connectiontypeid");
            //entity.Property(e => e.ConnectionType).HasColumnName("connectiontype");
            //entity.Property(e => e.OfficeSelectionId).HasColumnName("officeselectionid");
            //entity.Property(e => e.OfficeSelection).HasColumnName("officeselection");
            //entity.Property(e => e.SupplyTypeId).HasColumnName("supplytypeid");
            //entity.Property(e => e.SupplyType).HasColumnName("supplytype");

            //entity.Property(e => e.PurposeSupplyId).HasColumnName("purposesupplyid");
            //entity.Property(e => e.SupplyPurpose).HasColumnName("supplypurpose");
            //entity.Property(e => e.LoadTypeId).HasColumnName("loadtypeid");
            //entity.Property(e => e.LoadType).HasColumnName("loadtype");
            //entity.Property(e => e.Phase).HasColumnName("phase");
            //entity.Property(e => e.NetMeter).HasColumnName("netmeter");
            //entity.Property(e => e.TariffCategoryId).HasColumnName("tariffcategoryid");
            //entity.Property(e => e.TariffCategory).HasColumnName("tariffcategory");
            //entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("isactive");
            //entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("isdeleted");
            //entity.Property(e => e.Createdby).HasColumnName("createdby");
            //entity.Property(e => e.CreatedOn).HasColumnName("createdon");
            //entity.Property(e => e.Updatedby).HasColumnName("updatedby");
            //entity.Property(e => e.UpdatedOn).HasColumnName("updatedon");

            //entity.HasOne(e => e.Application)
            //    .WithMany(d => d.ApplicationConnection)
            //    .HasForeignKey(e => e.ApplicationId)
            //    .OnDelete(DeleteBehavior.ClientSetNull)
            //    .HasConstraintName("fk_connection_applicationid");
        }
        
    }
}

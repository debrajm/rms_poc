using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class TempTransBillArchivalConfiguration : IEntityTypeConfiguration<TemptransbillArchival>
    {
        public void Configure(EntityTypeBuilder<TemptransbillArchival> entity)
        {
            entity.HasKey(e => e.Id).HasName("temptransbillarchival_pkey");

            entity.ToTable("temptransbillarchival", "tmp");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Billinggroupdesc).HasColumnName("billinggroupdesc");
            entity.Property(e => e.Billstatus)
                .HasMaxLength(50)
                .HasColumnName("billstatus");
            entity.Property(e => e.Consumerid).HasColumnName("consumerid");
            entity.Property(e => e.Consumername)
                .HasMaxLength(500)
                .HasColumnName("consumername");
            entity.Property(e => e.Divisiondesc).HasColumnName("divisiondesc");
            entity.Property(e => e.Isamfcadd).HasColumnName("isamfcadd");
            entity.Property(e => e.Ismmfcadd).HasColumnName("ismmfcadd");
            entity.Property(e => e.Maxunit).HasColumnName("maxunit");
            entity.Property(e => e.Minunit).HasColumnName("minunit");
            entity.Property(e => e.Refid).HasColumnName("refid");
            entity.Property(e => e.Slabtype)
                .HasMaxLength(50)
                .HasColumnName("slabtype");
            entity.Property(e => e.Subdivisiondesc).HasColumnName("subdivisiondesc");
            entity.Property(e => e.Tariffcategorydesc)
                .HasMaxLength(500)
                .HasColumnName("tariffcategorydesc");
            entity.Property(e => e.Tariffcategoryid).HasColumnName("tariffcategoryid");
            entity.Property(e => e.Tariffcomponentid).HasColumnName("tariffcomponentid");
            entity.Property(e => e.Tariffcomponentlongdesc)
                .HasMaxLength(500)
                .HasColumnName("tariffcomponentlongdesc");
            entity.Property(e => e.Totalbillamount)
                .HasPrecision(18, 3)
                .HasColumnName("totalbillamount");
            entity.Property(e => e.Totalenergycharge)
                .HasPrecision(18, 3)
                .HasColumnName("totalenergycharge");
            entity.Property(e => e.Totalprice)
                .HasPrecision(18, 3)
                .HasColumnName("totalprice");
            entity.Property(e => e.Unitconsume).HasColumnName("unitconsume");
            entity.Property(e => e.Unitprice)
                .HasPrecision(10, 3)
                .HasColumnName("unitprice");
            entity.Property(e => e.Yearmonth).HasColumnName("yearmonth");
            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("isactive");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("isdeleted");
            entity.Property(e => e.Createdby).HasColumnName("createdby");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("createdon");
            entity.Property(e => e.Updatedby).HasColumnName("updatedby");
            entity.Property(e => e.UpdatedOn).HasColumnName("updateddate");
            entity.Property(e => e.Divisionid).HasColumnName("divisionid");
            entity.Property(e => e.Subdivisionid).HasColumnName("subdivisionid");
            entity.Property(e => e.Billinggroupid).HasColumnName("billinggroupid");
            entity.Property(e => e.Sectionid).HasColumnName("sectionid");
            entity.Property(e => e.Finyearid).HasColumnName("finyearid");
            entity.Property(e => e.Finyeardetailid).HasColumnName("finyeardetailid");
            entity.Property(e => e.IsCancelled).HasColumnName("iscancelled");
            entity.Property(e => e.CancelledBy).HasColumnName("cancelledby");
            entity.Property(e => e.CancelReason).HasColumnName("cancelreason");
            entity.Property(e => e.IsDeleted).HasColumnName("isdeleted");
            entity.Property(e => e.CancelReasonId).HasColumnName("cancelreasonid");
            entity.Property(e => e.CancelOtherReason).HasColumnName("cancelotherreason");
            entity.Property(e => e.BillDueDate).HasColumnName("billduedate");
            entity.Property(e => e.BillDate).HasColumnName("billdate");
        }
    }
}

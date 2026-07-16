using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class CRMSPaymentInfoConfiguration : IEntityTypeConfiguration<CRMSPaymentInfo>
    {
        public void Configure(EntityTypeBuilder<CRMSPaymentInfo> entity)
        {
            entity.HasKey(e => e.Id).HasName("pk_crms_payment_info_id");

            entity.ToTable("crms_payment_info", "trans");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");

            entity.Property(e => e.ConsumerApplicationNo).HasColumnName("consumer_application_no");
            entity.Property(e => e.CRMServiceRequestId).HasColumnName("crm_service_request_id");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.ReferenceNo).HasColumnName("reference_no");
            entity.Property(e => e.ApplicantName).HasColumnName("applicant_name");
            entity.Property(e => e.ConnectionType).HasColumnName("connection_type");
            entity.Property(e => e.Office).HasColumnName("office");
            entity.Property(e => e.SupplyType).HasColumnName("supply_type");
            entity.Property(e => e.LoadType).HasColumnName("load_type");
            entity.Property(e => e.Phase).HasColumnName("phase");
            entity.Property(e => e.TariffCategory).HasColumnName("tariff_category");
            entity.Property(e => e.TotalPayableAmount).HasPrecision(18, 3).HasColumnName("total_payable_amount");
            entity.Property(e => e.PaidAmount).HasPrecision(18, 3).HasColumnName("paid_amount");
            entity.Property(e => e.PaymentCollectionDate).HasColumnName("payment_collection_date");
            entity.Property(e => e.DueAmount).HasPrecision(18, 3).HasColumnName("due_amount");
            entity.Property(e => e.IsPaymentDone).HasColumnName("is_payment_done").HasDefaultValue(false);
            entity.Property(e => e.IsSyncedWithCRMS).HasColumnName("is_synced_with_crms").HasDefaultValue(false);
            entity.Property(e => e.IsCanceled).HasColumnName("is_canceled").HasDefaultValue(false);
            entity.Property(e => e.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false);
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Consumer)
                .WithMany(p => p.CRMSPaymentInfos)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("fk_crms_payment_info_consumer_id");
        }
    }
}

using EsaySoft.Rms.API.DataAccessLayer.Models.Master;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Master
{
    public class ConsumerConfiguration : IEntityTypeConfiguration<Consumer>
    {
        public void Configure(EntityTypeBuilder<Consumer> entity)
        {
            entity.HasKey(e => e.Consumerid).HasName("consumer_pkey");

            entity.ToTable("consumer", "master");

            entity.Property(e => e.Consumerid).UseIdentityAlwaysColumn().HasColumnName("consumer_id");
            entity.Property(e => e.ConsumerNo).HasMaxLength(100).HasColumnName("consumer_no");
            entity.Property(e => e.LegacyConsumerCode).HasMaxLength(100).HasColumnName("legacy_consumer_code");
            entity.Property(e => e.Accountno).HasMaxLength(50).HasColumnName("account_no");
            entity.Property(e => e.Adminhierarchyid).HasColumnName("admin_hierarchy_id");
            entity.Property(e => e.Billingcycleid).HasColumnName("billing_cycle_id");
            entity.Property(e => e.Billinggroupid).HasColumnName("billing_group_id");
            entity.Property(e => e.Connectiontype).HasColumnName("connection_type");
            entity.Property(e => e.Fullname).HasMaxLength(250).HasColumnName("full_name");
            entity.Property(e => e.Initialmeterunits).HasPrecision(12, 8).HasColumnName("initial_meter_units");
            entity.Property(e => e.Latitude).HasColumnName("latitude");
            entity.Property(e => e.Longitude).HasColumnName("longitude");
            entity.Property(e => e.Meterid).HasColumnName("meter_id");
            entity.Property(e => e.Organizationtype).HasColumnName("organization_type");
            entity.Property(e => e.Prvconsumerid).HasColumnName("prv_consumer_id");
            entity.Property(e => e.Walkingsequence).HasColumnName("walking_sequence");
            entity.Property(e => e.ConsumerPriority).HasColumnName("consumer_priority");
            entity.Property(e => e.PersonId).HasColumnName("person_id");
            entity.Property(e => e.NetworkHierarchyId).HasColumnName("network_hierarchy_id");
            entity.Property(e => e.BillDay).HasColumnName("bill_day").HasDefaultValue(30);
            entity.Property(e => e.AreaTypeid).HasColumnName("area_type_id");
            entity.Property(e => e.IsPublish).HasColumnName("is_publish").HasDefaultValue(false);
            entity.Property(e => e.CreditBalence).HasPrecision(12, 3).HasColumnName("credit_balence");
            entity.Property(e => e.MDMConsumerId).HasColumnName("mdm_consumer_id");

            entity.Property(e => e.ConsumerNoPrefix).HasMaxLength(100).HasColumnName("consumer_no_prefix");
            entity.Property(e => e.ConsumerSequenceNo).HasColumnName("consumer_sequence_no").HasDefaultValue(0);
            entity.Property(e => e.ApplicationNo).HasMaxLength(100).HasColumnName("application_no");
            entity.Property(e => e.ConsumerStatus).HasColumnName("consumer_status").HasDefaultValue(630);
            entity.Property(e => e.StatusChangeDate).HasColumnName("status_change_date");
            entity.Property(e => e.ServiceAccountNo).HasMaxLength(100).HasColumnName("service_account_no");
            entity.Property(e => e.BillPrintRequired).HasColumnName("bill_print_required").HasDefaultValue(true);
            entity.Property(e => e.IsEbillRequired).HasColumnName("is_ebill_required").HasDefaultValue(false);
            entity.Property(e => e.ApplicantType).HasColumnName("applicant_type").HasDefaultValue(851);
            entity.Property(e => e.IsDiscomEmployee).HasColumnName("is_discom_employee").HasDefaultValue(false);
            entity.Property(e => e.DiscomeEmpCode).HasMaxLength(100).HasColumnName("discom_emp_code");
            entity.Property(e => e.DiscomGradeDesignation).HasMaxLength(150).HasColumnName("discom_grade_designation");
            entity.Property(e => e.ConnectionPurposeId).HasColumnName("connection_purpose_id");
            entity.Property(e => e.ConsumerTransferTypeId).HasColumnName("consumer_transfer_type_id");
            entity.Property(e => e.ConsumerTransferDate).HasColumnName("consumer_transfer_date");

            entity.Property(e => e.IsActive).HasDefaultValue(true).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("CURRENT_TIMESTAMP").HasColumnName("created_on");
            entity.Property(e => e.Updatedby).HasColumnName("updated_by");
            entity.Property(e => e.UpdatedOn).HasColumnName("updated_on");

            entity.HasOne(d => d.Person).WithMany(p => p.Consumers)
                   .HasForeignKey(e => e.PersonId)
                   .HasConstraintName("consumer_person_id_fkey");

            entity.HasOne(d => d.Adminhierarchy).WithMany(p => p.Consumers)
                   .HasForeignKey(e => e.Adminhierarchyid)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("consumer_admin_hierarchy_id_fkey");

            entity.HasOne(d => d.Billinggroup).WithMany(p => p.Consumers)
                   .HasForeignKey(e => e.Billinggroupid)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("consumer_billing_group_id_fkey");

            entity.HasOne(d => d.NetworkHierarchy).WithMany(p => p.Consumers)
                   .HasForeignKey(e => e.NetworkHierarchyId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("consumer_network_hierarchy_id_fkey");

            entity.HasOne(d => d.ConnectionPurpose).WithMany(p => p.Consumers)
                     .HasForeignKey(e => e.ConnectionPurposeId)
                     .HasConstraintName("consumer_connection_purpose_id_fkey");

            entity.HasIndex(e => e.ConsumerNo, "consumer_consumer_no_key").IsUnique();

            entity.HasIndex(e => new { e.Adminhierarchyid, e.NetworkHierarchyId, e.Billingcycleid, e.Billinggroupid }).HasDatabaseName("ix_consumer_adminhierarchyid_networkid_billingcycle_billinggroup");
        }
    }
}
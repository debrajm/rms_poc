using EsaySoft.Rms.API.DataAccessLayer.Models.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EsaySoft.Rms.API.DataAccessLayer.ModelConfigurations.Transactions
{
    public class DataCounterConfiguration : IEntityTypeConfiguration<DataCounter>
    {
        public void Configure(EntityTypeBuilder<DataCounter> entity)
        {
            entity.HasKey(e => e.DataCounterId).HasName("datacounter_pkey");
            entity.ToTable("data_counter", "trans");

            entity.Property(e => e.DataCounterId)
                .UseIdentityAlwaysColumn()
                .HasColumnName("data_counter_id");
            entity.Property(e => e.MaxId).HasColumnName("max_id");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Table).HasColumnName("table");
            entity.Property(e => e.Createdby).HasColumnName("created_by");
            entity.Property(e => e.CreatedOn).HasColumnName("created_on");
            entity.Property(e => e.Limit).HasColumnName("limit");
            entity.Property(e => e.Profile).HasColumnName("profile");
            
            entity.Ignore(e => e.IsActive);
            entity.Ignore(e => e.IsDeleted);
            entity.Ignore(e => e.Updatedby);
            entity.Ignore(e => e.UpdatedOn);
        }
    }
}

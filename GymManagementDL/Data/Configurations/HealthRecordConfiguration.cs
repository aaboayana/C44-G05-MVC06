using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDL.Data.Configurations;

public class HealthRecordConfiguration:IEntityTypeConfiguration<HealthRecord>
{
    public void Configure(EntityTypeBuilder<HealthRecord> builder)
    {
        builder.ToTable("Members").HasKey(x=>x.Id);
        builder.HasOne<Member>().WithOne(x=>x.HealthRecord).HasForeignKey<HealthRecord>(x=>x.Id);
        builder.Ignore(x => x.UpdatedAt);
        builder.Ignore(x => x.CreatedAt);

    }
}
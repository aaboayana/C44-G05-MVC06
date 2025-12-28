using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDL.Data.Configurations;

public class PlanConfiguration:IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
        builder.Property(x => x.Description).HasColumnType("varchar").HasMaxLength(100);
        builder.Property(x => x.Price).HasPrecision(10, 2);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_PlanDurationCheck", "DurationDays between 1 and 365");
        });
    }
}
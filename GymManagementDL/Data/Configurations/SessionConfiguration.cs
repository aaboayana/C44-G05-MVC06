using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDL.Data.Configurations;

public class SessionConfiguration:IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable(tb =>
        {
            tb.HasCheckConstraint("CK_SessionCapacityCheck", "Capacity between 1 and 25");
            tb.HasCheckConstraint("CK_SessionEndDateCheck", "EndDate > StartDate");
        });

        builder.HasOne(x => x.Category).WithMany(x => x.Sessions).HasForeignKey(x => x.CategoryId);

        builder.HasOne(x => x.Trainer).WithMany(x => x.Sessions).HasForeignKey(x => x.TrainerId);
    }
}
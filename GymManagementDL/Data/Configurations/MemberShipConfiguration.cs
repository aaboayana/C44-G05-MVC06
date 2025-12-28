using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDL.Data.Configurations;

public class MemberShipConfiguration:IEntityTypeConfiguration<MemberShip>
{
    public void Configure(EntityTypeBuilder<MemberShip> builder)
    {
        builder.Property(x => x.CreatedAt)
            .HasColumnName("StartDate")
            .HasComputedColumnSql("GETDATE()");

        builder.HasKey(x => new
        {
            x.PlanId,
            x.MemberId,
        });
        builder.Ignore(x => x.Id);

    }
}
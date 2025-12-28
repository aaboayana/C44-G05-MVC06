using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDL.Data.Configurations;

public class MemberSessionConfiguration:IEntityTypeConfiguration<MemberSession>
{
    public void Configure(EntityTypeBuilder<MemberSession> builder)
    {
        builder.Property(x => x.CreatedAt).HasColumnName("BookingDate").HasDefaultValueSql("GETDATE()");
        builder.Ignore(x => x.Id);
        builder.HasKey(x =>new
        {
            x.MemberId,
            x.SessionId,
        });
    }
}
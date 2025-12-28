using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDL.Data.Configurations;

public class TrainerConfiguration:GymUserConfiguration<Trainer>,IEntityTypeConfiguration<Trainer>
{
    public new void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.Property(m => m.CreatedAt).HasColumnName("HireDate").HasDefaultValueSql("GETDATE()");

       base.Configure(builder);
    }
}
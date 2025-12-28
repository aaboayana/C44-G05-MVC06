using GymManagementDL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDL.Data.Configurations;

public class GymUserConfiguration<T>:IEntityTypeConfiguration<T>where T:GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(g => g.Name).HasColumnType("varchar").HasMaxLength(50);
        builder.Property(g => g.Email).HasColumnType("varchar").HasMaxLength(100);
        builder.Property(g => g.Phone).HasColumnType("varchar").HasMaxLength(11);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ValidEmailCheck", "Email Like '_%@_%._%' ");
            t.HasCheckConstraint("CK_ValidPhoneCheck", "Phone Like '01%' and Phone Not Like '%[^0-9]%' ");
        });

        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.Phone).IsUnique();

        builder.OwnsOne(x => x.Address, AddressBuilder =>
        {
            AddressBuilder.Property(a => a.Street)
                .HasColumnName("Street")
                .HasColumnType("varchar").HasMaxLength(30);

            AddressBuilder.Property(a => a.City)
                .HasColumnName("City")
                .HasColumnType("varchar").HasMaxLength(30);

            AddressBuilder.Property(a => a.BuildingNumber)
                .HasColumnName("BuildingNumber");
        });
    }
}
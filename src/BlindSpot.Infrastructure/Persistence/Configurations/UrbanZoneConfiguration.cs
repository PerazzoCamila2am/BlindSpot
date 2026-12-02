using BlindSpot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlindSpot.Infrastructure.Persistence.Configurations;

public sealed class UrbanZoneConfiguration
    : IEntityTypeConfiguration<UrbanZone>
{
    public void Configure(
        EntityTypeBuilder<UrbanZone> builder)
    {
        builder.ToTable("urban_zones");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Country)
            .HasMaxLength(100)
            .IsRequired();
    }
}

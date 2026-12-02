using BlindSpot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlindSpot.Infrastructure.Persistence.Configurations;

public sealed class PedestrianNodeConfiguration
    : IEntityTypeConfiguration<PedestrianNode>
{
    public void Configure(
        EntityTypeBuilder<PedestrianNode> builder)
    {
        builder.ToTable("pedestrian_nodes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.HasAlternateKey(x => new
        {
            x.ZoneId,
            x.Id
        });

        builder.HasOne<UrbanZone>()
            .WithMany()
            .HasForeignKey(x => x.ZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(x => x.Coordinate, coordinate =>
        {
            coordinate.Property(x => x.Latitude)
                .HasColumnName("latitude")
                .IsRequired();

            coordinate.Property(x => x.Longitude)
                .HasColumnName("longitude")
                .IsRequired();
        });

        builder.Navigation(x => x.Coordinate)
            .IsRequired();
    }
}

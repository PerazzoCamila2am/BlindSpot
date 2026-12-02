using BlindSpot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlindSpot.Infrastructure.Persistence.Configurations;

public sealed class PedestrianSegmentConfiguration
    : IEntityTypeConfiguration<PedestrianSegment>
{
    public void Configure(
        EntityTypeBuilder<PedestrianSegment> builder)
    {
        builder.ToTable("pedestrian_segments", table =>
        {
            table.HasCheckConstraint(
                "ck_segment_positive_distance",
                "\"DistanceMeters\" > 0");

            table.HasCheckConstraint(
                "ck_segment_different_nodes",
                "\"FromNodeId\" <> \"ToNodeId\"");
        });

        builder.Property(x => x.StreetName)
            .HasMaxLength(250);

        builder.Property(x => x.OsmWayId);

        builder.Property(x => x.IsEstimatedGeometry);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(40);

        builder.Property(x => x.VerificationStatus)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasOne<UrbanZone>()
            .WithMany()
            .HasForeignKey(x => x.ZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PedestrianNode>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.ZoneId,
                x.FromNodeId
            })
            .HasPrincipalKey(x => new
            {
                x.ZoneId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PedestrianNode>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.ZoneId,
                x.ToNodeId
            })
            .HasPrincipalKey(x => new
            {
                x.ZoneId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(x => x.Accessibility, attributes =>
        {
            attributes.Property(x => x.WidthMeters)
                .HasColumnName("width_meters");

            attributes.Property(x => x.SlopePercentage)
                .HasColumnName("slope_percentage");

            attributes.Property(x => x.StepCount)
                .HasColumnName("step_count");

            attributes.Property(x => x.HasObstacle)
                .HasColumnName("has_obstacle");

            attributes.Property(x => x.HasCurbRamp)
                .HasColumnName("has_curb_ramp");

            attributes.Property(x => x.IsSurfaceStable)
                .HasColumnName("is_surface_stable");
        });

        builder.Navigation(x => x.Accessibility)
            .IsRequired();

        builder.HasIndex(x => x.ZoneId);
    }
}


using BlindSpot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlindSpot.Infrastructure.Persistence.Configurations;

public sealed class DestinationConfiguration
    : IEntityTypeConfiguration<Destination>
{
    public void Configure(
        EntityTypeBuilder<Destination> builder)
    {
        builder.ToTable("destinations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(40);

        builder.HasOne<UrbanZone>()
            .WithMany()
            .HasForeignKey(x => x.ZoneId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PedestrianNode>()
            .WithMany()
            .HasForeignKey(x => new
            {
                x.ZoneId,
                x.NodeId
            })
            .HasPrincipalKey(x => new
            {
                x.ZoneId,
                x.Id
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}

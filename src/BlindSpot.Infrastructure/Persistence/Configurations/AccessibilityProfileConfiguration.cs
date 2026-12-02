using BlindSpot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlindSpot.Infrastructure.Persistence.Configurations;

public sealed class AccessibilityProfileConfiguration
    : IEntityTypeConfiguration<AccessibilityProfile>
{
    public void Configure(
        EntityTypeBuilder<AccessibilityProfile> builder)
    {
        builder.ToTable("accessibility_profiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(40);
    }
}

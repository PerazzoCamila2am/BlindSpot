using BlindSpot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BlindSpot.Infrastructure.Persistence.Configurations;

public sealed class UrbanInterventionConfiguration
    : IEntityTypeConfiguration<UrbanIntervention>
{
    public void Configure(
        EntityTypeBuilder<UrbanIntervention> builder)
    {
        builder.ToTable("urban_interventions", table =>
        {
            table.HasCheckConstraint(
                "ck_intervention_duration",
                "\"DurationDays\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(40);

        builder.Property(x => x.BlockedSegmentIds)
            .HasColumnType("uuid[]")
            .IsRequired();

        builder.Ignore(x => x.EndDate);

        builder.HasIndex(x => x.ScenarioId);
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlindSpot.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGeographicMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEstimatedGeometry",
                table: "pedestrian_segments",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "OsmWayId",
                table: "pedestrian_segments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StreetName",
                table: "pedestrian_segments",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEstimatedGeometry",
                table: "pedestrian_segments");

            migrationBuilder.DropColumn(
                name: "OsmWayId",
                table: "pedestrian_segments");

            migrationBuilder.DropColumn(
                name: "StreetName",
                table: "pedestrian_segments");
        }
    }
}

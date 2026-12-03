using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlindSpot.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDestinationGeographicLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "OsmNodeId",
                table: "destinations",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SourceLatitude",
                table: "destinations",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SourceLongitude",
                table: "destinations",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OsmNodeId",
                table: "destinations");

            migrationBuilder.DropColumn(
                name: "SourceLatitude",
                table: "destinations");

            migrationBuilder.DropColumn(
                name: "SourceLongitude",
                table: "destinations");
        }
    }
}

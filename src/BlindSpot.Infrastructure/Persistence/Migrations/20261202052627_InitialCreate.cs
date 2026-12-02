using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlindSpot.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "accessibility_profiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    MinimumWidthMeters = table.Column<double>(type: "double precision", nullable: true),
                    MaximumSlopePercentage = table.Column<double>(type: "double precision", nullable: true),
                    MaximumSteps = table.Column<int>(type: "integer", nullable: true),
                    RequiresCurbRamp = table.Column<bool>(type: "boolean", nullable: false),
                    RequiresStableSurface = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accessibility_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "urban_zones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_urban_zones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "pedestrian_nodes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uuid", nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: false),
                    longitude = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedestrian_nodes", x => x.Id);
                    table.UniqueConstraint("AK_pedestrian_nodes_ZoneId_Id", x => new { x.ZoneId, x.Id });
                    table.ForeignKey(
                        name: "FK_pedestrian_nodes_urban_zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "urban_zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "destinations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uuid", nullable: false),
                    NodeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    IsEssential = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_destinations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_destinations_pedestrian_nodes_ZoneId_NodeId",
                        columns: x => new { x.ZoneId, x.NodeId },
                        principalTable: "pedestrian_nodes",
                        principalColumns: new[] { "ZoneId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_destinations_urban_zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "urban_zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pedestrian_segments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ZoneId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromNodeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ToNodeId = table.Column<Guid>(type: "uuid", nullable: false),
                    DistanceMeters = table.Column<double>(type: "double precision", nullable: false),
                    Type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    width_meters = table.Column<double>(type: "double precision", nullable: true),
                    slope_percentage = table.Column<double>(type: "double precision", nullable: true),
                    step_count = table.Column<int>(type: "integer", nullable: true),
                    has_obstacle = table.Column<bool>(type: "boolean", nullable: true),
                    has_curb_ramp = table.Column<bool>(type: "boolean", nullable: true),
                    is_surface_stable = table.Column<bool>(type: "boolean", nullable: true),
                    VerificationStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pedestrian_segments", x => x.Id);
                    table.CheckConstraint("ck_segment_different_nodes", "\"FromNodeId\" <> \"ToNodeId\"");
                    table.CheckConstraint("ck_segment_positive_distance", "\"DistanceMeters\" > 0");
                    table.ForeignKey(
                        name: "FK_pedestrian_segments_pedestrian_nodes_ZoneId_FromNodeId",
                        columns: x => new { x.ZoneId, x.FromNodeId },
                        principalTable: "pedestrian_nodes",
                        principalColumns: new[] { "ZoneId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedestrian_segments_pedestrian_nodes_ZoneId_ToNodeId",
                        columns: x => new { x.ZoneId, x.ToNodeId },
                        principalTable: "pedestrian_nodes",
                        principalColumns: new[] { "ZoneId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pedestrian_segments_urban_zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "urban_zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_destinations_ZoneId_NodeId",
                table: "destinations",
                columns: new[] { "ZoneId", "NodeId" });

            migrationBuilder.CreateIndex(
                name: "IX_pedestrian_segments_ZoneId",
                table: "pedestrian_segments",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_pedestrian_segments_ZoneId_FromNodeId",
                table: "pedestrian_segments",
                columns: new[] { "ZoneId", "FromNodeId" });

            migrationBuilder.CreateIndex(
                name: "IX_pedestrian_segments_ZoneId_ToNodeId",
                table: "pedestrian_segments",
                columns: new[] { "ZoneId", "ToNodeId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "accessibility_profiles");

            migrationBuilder.DropTable(
                name: "destinations");

            migrationBuilder.DropTable(
                name: "pedestrian_segments");

            migrationBuilder.DropTable(
                name: "pedestrian_nodes");

            migrationBuilder.DropTable(
                name: "urban_zones");
        }
    }
}

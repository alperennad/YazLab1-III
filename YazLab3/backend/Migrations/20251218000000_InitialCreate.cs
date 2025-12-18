using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stations", x => x.Id);
                    table.UniqueConstraint("AK_Stations_Name", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    RentalCost = table.Column<decimal>(type: "TEXT", nullable: false),
                    IsRented = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VehicleId = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalDistance = table.Column<decimal>(type: "TEXT", nullable: false),
                    FuelCost = table.Column<decimal>(type: "TEXT", nullable: false),
                    RentalCost = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalCost = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalWeight = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    PlannedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Routes_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cargos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StationId = table.Column<int>(type: "INTEGER", nullable: false),
                    Weight = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    RouteId = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cargos_Routes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "Routes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Cargos_Stations_StationId",
                        column: x => x.StationId,
                        principalTable: "Stations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RouteStops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RouteId = table.Column<int>(type: "INTEGER", nullable: false),
                    StationId = table.Column<int>(type: "INTEGER", nullable: false),
                    Sequence = table.Column<int>(type: "INTEGER", nullable: false),
                    DistanceFromPrevious = table.Column<decimal>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RouteStops_Routes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "Routes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RouteStops_Stations_StationId",
                        column: x => x.StationId,
                        principalTable: "Stations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Stations",
                columns: new[] { "Id", "CreatedAt", "Latitude", "Longitude", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.7732, 29.6833, "Başiskele" },
                    { 2, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.8245, 29.7567, "Çayırova" },
                    { 3, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.7833, 29.8667, "Darıca" },
                    { 4, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.7342, 29.7667, "Derince" },
                    { 5, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.9167, 29.95, "Dilovası" },
                    { 6, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.895, 29.45, "Gebze" },
                    { 7, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.6667, 29.6333, "Gölcük" },
                    { 8, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 41.2833, 29.5833, "Kandıra" },
                    { 9, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.95, 29.55, "Karamürsel" },
                    { 10, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.75, 29.4333, "Kartepe" },
                    { 11, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.65, 29.8333, "Körfez" },
                    { 12, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), 40.7667, 29.9333, "İzmit" }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Capacity", "CreatedAt", "IsRented", "Name", "RentalCost" },
                values: new object[,]
                {
                    { 1, 500, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), false, "Vehicle 1", 0m },
                    { 2, 750, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), false, "Vehicle 2", 0m },
                    { 3, 1000, new DateTime(2025, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), false, "Vehicle 3", 0m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cargos_RouteId",
                table: "Cargos",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_Cargos_StationId",
                table: "Cargos",
                column: "StationId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteStops_RouteId",
                table: "RouteStops",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteStops_StationId",
                table: "RouteStops",
                column: "StationId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_VehicleId",
                table: "Routes",
                column: "VehicleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cargos");

            migrationBuilder.DropTable(
                name: "RouteStops");

            migrationBuilder.DropTable(
                name: "Routes");

            migrationBuilder.DropTable(
                name: "Stations");

            migrationBuilder.DropTable(
                name: "Vehicles");
        }
    }
}

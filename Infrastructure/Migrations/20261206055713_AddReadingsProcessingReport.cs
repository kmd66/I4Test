using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace I4Test.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReadingsProcessingReport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Accept",
                table: "SensorRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ReadingsProcessingReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TotalLinesRead = table.Column<int>(type: "int", nullable: false),
                    ParsedReadings = table.Column<int>(type: "int", nullable: false),
                    StoredReadings = table.Column<int>(type: "int", nullable: false),
                    DuplicatesRemoved = table.Column<int>(type: "int", nullable: false),
                    InvalidRecordsRejected = table.Column<int>(type: "int", nullable: false),
                    RulesLoaded = table.Column<int>(type: "int", nullable: false),
                    RuleEvaluationsPerformed = table.Column<int>(type: "int", nullable: false),
                    AcceptableReadings = table.Column<int>(type: "int", nullable: false),
                    UnacceptableReadings = table.Column<int>(type: "int", nullable: false),
                    RuleViolations = table.Column<int>(type: "int", nullable: false),
                    AlertsGenerated = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReadingsProcessingReports", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReadingsProcessingReports");

            migrationBuilder.DropColumn(
                name: "Accept",
                table: "SensorRecords");
        }
    }
}

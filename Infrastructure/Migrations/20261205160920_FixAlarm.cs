using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace I4Test.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixAlarm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PeakValue",
                table: "Alarms",
                newName: "MinValue");

            migrationBuilder.AddColumn<double>(
                name: "MaxValue",
                table: "Alarms",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxValue",
                table: "Alarms");

            migrationBuilder.RenameColumn(
                name: "MinValue",
                table: "Alarms",
                newName: "PeakValue");
        }
    }
}

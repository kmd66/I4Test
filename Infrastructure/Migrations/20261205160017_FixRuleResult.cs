using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace I4Test.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixRuleResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsViolated",
                table: "RuleResults");

            migrationBuilder.DropColumn(
                name: "Reason",
                table: "RuleResults");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsViolated",
                table: "RuleResults",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Reason",
                table: "RuleResults",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}

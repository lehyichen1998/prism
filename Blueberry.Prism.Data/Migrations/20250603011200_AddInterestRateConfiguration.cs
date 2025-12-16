using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInterestRateConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "interest_rate_configurations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    spread_group = table.Column<string>(type: "text", nullable: false),
                    annual_interest_rate = table.Column<decimal>(type: "numeric", nullable: false),
                    effective_from = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_until = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_interest_rate_configurations", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_interest_rate_configurations_effective_from_effective_until",
                table: "interest_rate_configurations",
                columns: new[] { "effective_from", "effective_until" });

            migrationBuilder.CreateIndex(
                name: "ix_interest_rate_configurations_spread_group",
                table: "interest_rate_configurations",
                column: "spread_group");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "interest_rate_configurations");
        }
    }
}

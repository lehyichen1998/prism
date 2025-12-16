using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLiquiditySymbolAlertsEnabledColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "alerts_enabled",
                table: "liquidity_symbol_mappings",
                type: "boolean",
                nullable: false,
                defaultValue: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "alerts_enabled", table: "liquidity_symbol_mappings");
        }
    }
}

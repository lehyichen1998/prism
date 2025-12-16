using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameColumnToHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "swap_amounts",
                table: "report_histories",
                newName: "history"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "history",
                table: "report_histories",
                newName: "swap_amounts"
            );
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReportTypeColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_a_book_swap_histories",
                table: "a_book_swap_histories"
            );

            migrationBuilder.AddColumn<string>(
                name: "report_type",
                table: "a_book_swap_histories",
                type: "text",
                nullable: false,
                defaultValue: "SwapHistory"
            );

            migrationBuilder.AddPrimaryKey(
                name: "pk_a_book_swap_histories",
                table: "a_book_swap_histories",
                columns: new[] { "date", "report_type" }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_a_book_swap_histories",
                table: "a_book_swap_histories"
            );

            migrationBuilder.DropColumn(name: "report_type", table: "a_book_swap_histories");

            migrationBuilder.AddPrimaryKey(
                name: "pk_a_book_swap_histories",
                table: "a_book_swap_histories",
                column: "date"
            );
        }
    }
}

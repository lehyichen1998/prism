using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameTableToReportHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "a_book_swap_histories");

            migrationBuilder.CreateTable(
                name: "report_histories",
                columns: table => new
                {
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    report_type = table.Column<string>(
                        type: "text",
                        nullable: false,
                        defaultValue: "SwapHistory"
                    ),
                    swap_amounts = table.Column<string>(type: "jsonb", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_histories", x => new { x.date, x.report_type });
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "report_histories");

            migrationBuilder.CreateTable(
                name: "a_book_swap_histories",
                columns: table => new
                {
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    report_type = table.Column<string>(
                        type: "text",
                        nullable: false,
                        defaultValue: "SwapHistory"
                    ),
                    swap_amounts = table.Column<string>(type: "jsonb", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "pk_a_book_swap_histories",
                        x => new { x.date, x.report_type }
                    );
                }
            );
        }
    }
}

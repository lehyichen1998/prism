using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddABookSwapHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "a_book_swap_histories",
                columns: table => new
                {
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    swap_amounts = table.Column<Dictionary<int, decimal>>(
                        type: "jsonb",
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_a_book_swap_histories", x => x.date);
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "a_book_swap_histories");
        }
    }
}

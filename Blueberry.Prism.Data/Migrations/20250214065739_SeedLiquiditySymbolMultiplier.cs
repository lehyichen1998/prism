using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedLiquiditySymbolMultiplier : Migration
    {
        public class ContentCsvRecord
        {
            public string Symbol { get; set; }
            public decimal Multiplier { get; set; }
        }

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Migrations",
                "SeedData",
                "LiquiditySymbolMultiplier.csv"
            );

            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var records = csv.GetRecords<ContentCsvRecord>();

            foreach (var record in records)
            {
                migrationBuilder.InsertData(
                    table: "liquidity_symbol_multipliers",
                    columns: new[] { "symbol", "multiplier" },
                    values: new object[] { record.Symbol, record.Multiplier }
                );
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) { }
    }
}

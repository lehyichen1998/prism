using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedLiquiditySymbolMapping : Migration
    {
        public class ContentCsvRecord
        {
            public string Provider { get; set; }
            public string Symbol { get; set; }
            public string ProviderSymbol { get; set; }
        }

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Migrations",
                "SeedData",
                "LiquiditySymbolMapping.csv"
            );

            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var records = csv.GetRecords<ContentCsvRecord>();

            foreach (var record in records)
            {
                migrationBuilder.InsertData(
                    table: "liquidity_symbol_mappings",
                    columns: new[] { "provider", "symbol", "provider_symbol" },
                    values: new object[] { record.Provider, record.Symbol, record.ProviderSymbol }
                );
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) { }
    }
}

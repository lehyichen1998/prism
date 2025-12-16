using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blueberry.Prism.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedInterestRateConfiguration : Migration
    {
        public class ContentCsvRecord
        {
            public string SpreadGroup { get; set; }
            public double InterestRate { get; set; }
        }
        
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Migrations",
                "SeedData",
                "InitialInterestRates.csv"
            );

            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            var records = csv.GetRecords<ContentCsvRecord>();

            foreach (var record in records)
            {
                migrationBuilder.InsertData(
                    table: "interest_rate_configurations",
                    columns: new[] { "spread_group", "annual_interest_rate", "effective_from" },
                    values: new object[] { record.SpreadGroup, record.InterestRate, new DateOnly(2025, 6, 1) }
                );
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
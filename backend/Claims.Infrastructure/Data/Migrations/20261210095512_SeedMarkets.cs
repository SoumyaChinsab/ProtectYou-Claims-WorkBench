using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Claims.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedMarkets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Markets",
                columns: new[] { "MarketId", "CountryCode", "CurrencyCode", "Name" },
                values: new object[,]
                {
                    { 1, "US", "USD", "United States" },
                    { 2, "GB", "GBP", "United Kingdom" },
                    { 3, "IN", "INR", "India" },
                    { 4, "AU", "AUD", "Australia" },
                    { 5, "CA", "CAD", "Canada" },
                    { 6, "DE", "EUR", "Germany" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Markets",
                keyColumn: "MarketId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Markets",
                keyColumn: "MarketId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Markets",
                keyColumn: "MarketId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Markets",
                keyColumn: "MarketId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Markets",
                keyColumn: "MarketId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Markets",
                keyColumn: "MarketId",
                keyValue: 6);
        }
    }
}

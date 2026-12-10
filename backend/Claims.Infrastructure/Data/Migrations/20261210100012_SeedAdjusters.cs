using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Claims.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdjusters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Adjusters",
                columns: new[] { "AdjusterId", "Email", "FirstName", "IsActive", "LastName", "MarketId" },
                values: new object[,]
                {
                    { 1, "blessy.novina@protectyou.com", "Blessy", true, "Novina", 1 },
                    { 2, "usha.pradeepthi@protectyou.com", "Usha", true, "Pradeepthi", 2 },
                    { 3, "arjun.reddy@protectyou.com", "Arjun", true, "Reddy", 3 },
                    { 4, "soumya.chinsab@protectyou.com", "soumya", true, "chinsab", 4 },
                    { 5, "bindu.reddy@protectyou.com", "Bindu", true, "Reddy", 5 },
                    { 6, "sophie.miller@protectyou.com", "Sophie", true, "Miller", 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Adjusters",
                keyColumn: "AdjusterId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Adjusters",
                keyColumn: "AdjusterId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Adjusters",
                keyColumn: "AdjusterId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Adjusters",
                keyColumn: "AdjusterId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Adjusters",
                keyColumn: "AdjusterId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Adjusters",
                keyColumn: "AdjusterId",
                keyValue: 6);
        }
    }
}

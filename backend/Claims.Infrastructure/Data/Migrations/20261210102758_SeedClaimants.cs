using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Claims.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedClaimants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Claimants",
                columns: new[] { "ClaimantId", "Address", "Email", "FirstName", "LastName", "Phone" },
                values: new object[,]
                {
                    { 1, "New York, USA", "michael.johnson@example.com", "Michael", "Johnson", "+12025550101" },
                    { 2, "London, UK", "sarah.williams@example.com", "Sarah", "Williams", "+442071234567" },
                    { 3, "Hyderabad, India", "rahul.sharma@example.com", "Rahul", "Sharma", "+919876543210" },
                    { 4, "Sydney, Australia", "james.wilson@example.com", "James", "Wilson", "+61291234567" },
                    { 5, "Toronto, Canada", "emily.brown@example.com", "Emily", "Brown", "+14165550123" },
                    { 6, "Berlin, Germany", null, "Thomas", "Muller", "+4915123456789" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Claimants",
                keyColumn: "ClaimantId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Claimants",
                keyColumn: "ClaimantId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Claimants",
                keyColumn: "ClaimantId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Claimants",
                keyColumn: "ClaimantId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Claimants",
                keyColumn: "ClaimantId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Claimants",
                keyColumn: "ClaimantId",
                keyValue: 6);
        }
    }
}

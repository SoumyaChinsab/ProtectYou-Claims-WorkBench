using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Claims.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedClaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Claims",
                columns: new[] { "ClaimId", "AdjusterId", "ClaimNumber", "ClaimType", "ClaimantId", "EstimatedLiability", "EventId", "PaidAmount", "PolicyId", "ReportedDate", "Status", "Version" },
                values: new object[,]
                {
                    { 1, 1, "CLM-2026-0001", 2, 1, 12000m, 1, 0m, 1, new DateTime(2026, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new Guid("11111111-1111-1111-1111-111111111111") },
                    { 2, 2, "CLM-2026-0002", 2, 2, 8000m, 2, 0m, 3, new DateTime(2026, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new Guid("22222222-2222-2222-2222-222222222222") },
                    { 3, 3, "CLM-2026-0003", 2, 3, 150000m, 3, 50000m, 5, new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new Guid("33333333-3333-3333-3333-333333333333") },
                    { 4, 4, "CLM-2026-0004", 1, 4, 75000m, 4, 0m, 8, new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new Guid("44444444-4444-4444-4444-444444444444") },
                    { 5, 5, "CLM-2026-0005", 1, 5, 90000m, 5, 85000m, 10, new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, new Guid("55555555-5555-5555-5555-555555555555") },
                    { 6, 6, "CLM-2026-0006", 1, 6, 40000m, 6, 0m, 12, new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, new Guid("66666666-6666-6666-6666-666666666666") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "ClaimId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "ClaimId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "ClaimId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "ClaimId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "ClaimId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Claims",
                keyColumn: "ClaimId",
                keyValue: 6);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Claims.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedClaimEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ClaimEvents",
                columns: new[] { "EventId", "Description", "EventDate", "EventType", "Location" },
                values: new object[,]
                {
                    { 1, "Vehicle collision at a city intersection.", new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vehicle Collision", "New York, USA" },
                    { 2, "Vehicle reported stolen from a parking area.", new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vehicle Theft", "London, UK" },
                    { 3, "Two-vehicle accident during heavy traffic.", new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Road Accident", "Hyderabad, India" },
                    { 4, "Fire damage reported at a residential property.", new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Property Fire", "Sydney, Australia" },
                    { 5, "Water leakage caused damage to the property.", new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Water Damage", "Toronto, Canada" },
                    { 6, "Storm caused damage to the property's roof.", new DateTime(2026, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Storm Damage", "Berlin, Germany" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ClaimEvents",
                keyColumn: "EventId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ClaimEvents",
                keyColumn: "EventId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ClaimEvents",
                keyColumn: "EventId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ClaimEvents",
                keyColumn: "EventId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ClaimEvents",
                keyColumn: "EventId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ClaimEvents",
                keyColumn: "EventId",
                keyValue: 6);
        }
    }
}

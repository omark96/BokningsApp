using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EFCore.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 1, 1), 1 });

            migrationBuilder.InsertData(
                table: "Bookers",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "Anna" },
                    { 3, "Erik" },
                    { 4, "Maria" },
                    { 5, "Johan" },
                    { 6, "Eva" },
                    { 7, "Karl" },
                    { 8, "Karin" },
                    { 9, "Anders" },
                    { 10, "Lena" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Date", "Id", "BookerId", "RoomId" },
                values: new object[] { new DateOnly(2026, 4, 1), 1, 1, 1 });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "Mötesrum A" },
                    { 3, "Mötesrum B" },
                    { 4, "Konferensrummet" },
                    { 5, "Grupprum 1" },
                    { 6, "Grupprum 2" },
                    { 7, "Fikarummet" },
                    { 8, "Labbet" },
                    { 9, "Styrelserummet" },
                    { 10, "Aulan" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Date", "Id", "BookerId", "RoomId" },
                values: new object[,]
                {
                    { new DateOnly(2026, 4, 2), 2, 2, 2 },
                    { new DateOnly(2026, 4, 3), 3, 3, 3 },
                    { new DateOnly(2026, 4, 4), 4, 4, 4 },
                    { new DateOnly(2026, 4, 5), 5, 5, 5 },
                    { new DateOnly(2026, 4, 6), 6, 6, 6 },
                    { new DateOnly(2026, 4, 7), 7, 7, 7 },
                    { new DateOnly(2026, 4, 8), 8, 8, 8 },
                    { new DateOnly(2026, 4, 9), 9, 9, 9 },
                    { new DateOnly(2026, 4, 10), 10, 10, 10 },
                    { new DateOnly(2026, 4, 11), 11, 1, 2 },
                    { new DateOnly(2026, 4, 12), 12, 2, 3 },
                    { new DateOnly(2026, 4, 13), 13, 3, 4 },
                    { new DateOnly(2026, 4, 14), 14, 4, 5 },
                    { new DateOnly(2026, 4, 15), 15, 5, 6 },
                    { new DateOnly(2026, 4, 16), 16, 6, 7 },
                    { new DateOnly(2026, 4, 17), 17, 7, 8 },
                    { new DateOnly(2026, 4, 18), 18, 8, 9 },
                    { new DateOnly(2026, 4, 19), 19, 9, 10 },
                    { new DateOnly(2026, 4, 20), 20, 10, 1 },
                    { new DateOnly(2026, 4, 21), 21, 1, 3 },
                    { new DateOnly(2026, 4, 22), 22, 2, 4 },
                    { new DateOnly(2026, 4, 23), 23, 3, 5 },
                    { new DateOnly(2026, 4, 24), 24, 4, 6 },
                    { new DateOnly(2026, 4, 25), 25, 5, 7 },
                    { new DateOnly(2026, 4, 26), 26, 6, 8 },
                    { new DateOnly(2026, 4, 27), 27, 7, 9 },
                    { new DateOnly(2026, 4, 28), 28, 8, 10 },
                    { new DateOnly(2026, 4, 29), 29, 9, 1 },
                    { new DateOnly(2026, 4, 30), 30, 10, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 1), 1 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 2), 2 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 3), 3 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 4), 4 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 5), 5 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 6), 6 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 7), 7 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 8), 8 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 9), 9 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 10), 10 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 11), 11 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 12), 12 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 13), 13 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 14), 14 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 15), 15 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 16), 16 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 17), 17 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 18), 18 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 19), 19 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 20), 20 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 21), 21 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 22), 22 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 23), 23 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 24), 24 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 25), 25 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 26), 26 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 27), 27 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 28), 28 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 29), 29 });

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumns: new[] { "Date", "Id" },
                keyValues: new object[] { new DateOnly(2026, 4, 30), 30 });

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Date", "Id", "BookerId", "RoomId" },
                values: new object[] { new DateOnly(2026, 1, 1), 1, 1, 1 });
        }
    }
}

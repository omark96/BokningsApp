using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EFCore.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bookers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    BookerId = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Bookers_BookerId",
                        column: x => x.BookerId,
                        principalTable: "Bookers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Bookers",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Olle" },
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
                table: "Rooms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Testrum" },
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
                columns: new[] { "Id", "BookerId", "Date", "RoomId" },
                values: new object[,]
                {
                    { 1, 1, new DateOnly(2026, 4, 1), 1 },
                    { 2, 2, new DateOnly(2026, 4, 2), 2 },
                    { 3, 3, new DateOnly(2026, 4, 3), 3 },
                    { 4, 4, new DateOnly(2026, 4, 4), 4 },
                    { 5, 5, new DateOnly(2026, 4, 5), 5 },
                    { 6, 6, new DateOnly(2026, 4, 6), 6 },
                    { 7, 7, new DateOnly(2026, 4, 7), 7 },
                    { 8, 8, new DateOnly(2026, 4, 8), 8 },
                    { 9, 9, new DateOnly(2026, 4, 9), 9 },
                    { 10, 10, new DateOnly(2026, 4, 10), 10 },
                    { 11, 1, new DateOnly(2026, 4, 11), 2 },
                    { 12, 2, new DateOnly(2026, 4, 12), 3 },
                    { 13, 3, new DateOnly(2026, 4, 13), 4 },
                    { 14, 4, new DateOnly(2026, 4, 14), 5 },
                    { 15, 5, new DateOnly(2026, 4, 15), 6 },
                    { 16, 6, new DateOnly(2026, 4, 16), 7 },
                    { 17, 7, new DateOnly(2026, 4, 17), 8 },
                    { 18, 8, new DateOnly(2026, 4, 18), 9 },
                    { 19, 9, new DateOnly(2026, 4, 19), 10 },
                    { 20, 10, new DateOnly(2026, 4, 20), 1 },
                    { 21, 1, new DateOnly(2026, 4, 21), 3 },
                    { 22, 2, new DateOnly(2026, 4, 22), 4 },
                    { 23, 3, new DateOnly(2026, 4, 23), 5 },
                    { 24, 4, new DateOnly(2026, 4, 24), 6 },
                    { 25, 5, new DateOnly(2026, 4, 25), 7 },
                    { 26, 6, new DateOnly(2026, 4, 26), 8 },
                    { 27, 7, new DateOnly(2026, 4, 27), 9 },
                    { 28, 8, new DateOnly(2026, 4, 28), 10 },
                    { 29, 9, new DateOnly(2026, 4, 29), 1 },
                    { 30, 10, new DateOnly(2026, 4, 30), 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookerId",
                table: "Bookings",
                column: "BookerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId_Date",
                table: "Bookings",
                columns: new[] { "RoomId", "Date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Bookers");

            migrationBuilder.DropTable(
                name: "Rooms");
        }
    }
}

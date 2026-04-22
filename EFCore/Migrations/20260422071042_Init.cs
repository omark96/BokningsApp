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
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                table: "Users",
                columns: new[] { "Id", "Name", "Role" },
                values: new object[,]
                {
                    { 1, "Admin", 1 },
                    { 2, "Anna", 2 },
                    { 3, "Erik", 2 },
                    { 4, "Maria", 2 },
                    { 5, "Johan", 2 },
                    { 6, "Eva", 2 },
                    { 7, "Karl", 2 },
                    { 8, "Karin", 2 },
                    { 9, "Anders", 2 },
                    { 10, "Lena", 2 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "Date", "RoomId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 4, 1), 1, 1 },
                    { 2, new DateOnly(2026, 4, 2), 2, 2 },
                    { 3, new DateOnly(2026, 4, 3), 3, 3 },
                    { 4, new DateOnly(2026, 4, 4), 4, 4 },
                    { 5, new DateOnly(2026, 4, 5), 5, 5 },
                    { 6, new DateOnly(2026, 4, 6), 6, 6 },
                    { 7, new DateOnly(2026, 4, 7), 7, 7 },
                    { 8, new DateOnly(2026, 4, 8), 8, 8 },
                    { 9, new DateOnly(2026, 4, 9), 9, 9 },
                    { 10, new DateOnly(2026, 4, 10), 10, 10 },
                    { 11, new DateOnly(2026, 4, 11), 2, 1 },
                    { 12, new DateOnly(2026, 4, 12), 3, 2 },
                    { 13, new DateOnly(2026, 4, 13), 4, 3 },
                    { 14, new DateOnly(2026, 4, 14), 5, 4 },
                    { 15, new DateOnly(2026, 4, 15), 6, 5 },
                    { 16, new DateOnly(2026, 4, 16), 7, 6 },
                    { 17, new DateOnly(2026, 4, 17), 8, 7 },
                    { 18, new DateOnly(2026, 4, 18), 9, 8 },
                    { 19, new DateOnly(2026, 4, 19), 10, 9 },
                    { 20, new DateOnly(2026, 4, 20), 1, 10 },
                    { 21, new DateOnly(2026, 4, 21), 3, 1 },
                    { 22, new DateOnly(2026, 4, 22), 4, 2 },
                    { 23, new DateOnly(2026, 4, 23), 5, 3 },
                    { 24, new DateOnly(2026, 4, 24), 6, 4 },
                    { 25, new DateOnly(2026, 4, 25), 7, 5 },
                    { 26, new DateOnly(2026, 4, 26), 8, 6 },
                    { 27, new DateOnly(2026, 4, 27), 9, 7 },
                    { 28, new DateOnly(2026, 4, 28), 10, 8 },
                    { 29, new DateOnly(2026, 4, 29), 1, 9 },
                    { 30, new DateOnly(2026, 4, 30), 2, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId_Date",
                table: "Bookings",
                columns: new[] { "RoomId", "Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

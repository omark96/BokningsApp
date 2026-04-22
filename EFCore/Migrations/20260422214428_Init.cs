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
                name: "Features",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Features", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: false)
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
                    UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeatureRoom",
                columns: table => new
                {
                    FeaturesId = table.Column<int>(type: "int", nullable: false),
                    RoomsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureRoom", x => new { x.FeaturesId, x.RoomsId });
                    table.ForeignKey(
                        name: "FK_FeatureRoom_Features_FeaturesId",
                        column: x => x.FeaturesId,
                        principalTable: "Features",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeatureRoom_Rooms_RoomsId",
                        column: x => x.RoomsId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProfiles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Features",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Projector" },
                    { 2, "Whiteboard" },
                    { 3, "Conference Phone" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Name", "Seats" },
                values: new object[,]
                {
                    { 1, "Test Room", 5 },
                    { 2, "Meeting Room A", 10 },
                    { 3, "Meeting Room B", 10 },
                    { 4, "Conference Room", 15 },
                    { 5, "Group Room 1", 4 },
                    { 6, "Group Room 2", 4 },
                    { 7, "Break Room", 20 },
                    { 8, "Lab", 3 },
                    { 9, "Boardroom", 12 },
                    { 10, "Auditorium", 200 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Password", "Role", "UserName" },
                values: new object[,]
                {
                    { 1, "123", 1, "admin" },
                    { 2, "123", 2, "anna" },
                    { 3, "123", 2, "erik" },
                    { 4, "123", 2, "maria" },
                    { 5, "123", 2, "johan" },
                    { 6, "123", 2, "eva" },
                    { 7, "123", 2, "karl" },
                    { 8, "123", 2, "karin" },
                    { 9, "123", 2, "anders" },
                    { 10, "123", 2, "lena" }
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

            migrationBuilder.InsertData(
                table: "FeatureRoom",
                columns: new[] { "FeaturesId", "RoomsId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 1, 5 },
                    { 1, 6 },
                    { 1, 8 },
                    { 1, 9 },
                    { 1, 10 },
                    { 2, 1 },
                    { 2, 2 },
                    { 2, 3 },
                    { 2, 4 },
                    { 2, 9 },
                    { 3, 4 },
                    { 3, 9 }
                });

            migrationBuilder.InsertData(
                table: "UserProfiles",
                columns: new[] { "Id", "Email", "Name", "PhoneNumber", "UserId" },
                values: new object[,]
                {
                    { 1, "admin@example.com", "Admin", "0701928374", 1 },
                    { 2, "anna@example.com", "Anna", "0708273645", 2 },
                    { 3, "erik@example.com", "Erik", "0705512349", 3 },
                    { 4, "maria@example.com", "Maria", "0706623410", 4 },
                    { 5, "johan@example.com", "Johan", "0707734521", 5 },
                    { 6, "eva@example.com", "Eva", "0708845632", 6 },
                    { 7, "karl@example.com", "Karl", "0709956743", 7 },
                    { 8, "karin@example.com", "Karin", "0701167854", 8 },
                    { 9, "anders@example.com", "Anders", "0702278965", 9 },
                    { 10, "lena@example.com", "Lena", "0703389076", 10 }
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

            migrationBuilder.CreateIndex(
                name: "IX_FeatureRoom_RoomsId",
                table: "FeatureRoom",
                column: "RoomsId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_Email",
                table: "UserProfiles",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_PhoneNumber",
                table: "UserProfiles",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_UserId",
                table: "UserProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "FeatureRoom");

            migrationBuilder.DropTable(
                name: "UserProfiles");

            migrationBuilder.DropTable(
                name: "Features");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}

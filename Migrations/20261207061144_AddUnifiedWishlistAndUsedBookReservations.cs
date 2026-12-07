using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookstore2k9.Migrations
{
    /// <inheritdoc />
    public partial class AddUnifiedWishlistAndUsedBookReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavedUsedBooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentUserId = table.Column<int>(type: "int", nullable: false),
                    UsedBookId = table.Column<int>(type: "int", nullable: false),
                    SavedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedUsedBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavedUsedBooks_StudentUsers_StudentUserId",
                        column: x => x.StudentUserId,
                        principalTable: "StudentUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SavedUsedBooks_UsedBooks_UsedBookId",
                        column: x => x.UsedBookId,
                        principalTable: "UsedBooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsedBookReservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsedBookId = table.Column<int>(type: "int", nullable: false),
                    StudentUserId = table.Column<int>(type: "int", nullable: true),
                    CustomerName = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    CustomerContact = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    ReservedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsedBookReservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsedBookReservations_StudentUsers_StudentUserId",
                        column: x => x.StudentUserId,
                        principalTable: "StudentUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_UsedBookReservations_UsedBooks_UsedBookId",
                        column: x => x.UsedBookId,
                        principalTable: "UsedBooks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavedUsedBooks_StudentUserId_UsedBookId",
                table: "SavedUsedBooks",
                columns: new[] { "StudentUserId", "UsedBookId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SavedUsedBooks_UsedBookId",
                table: "SavedUsedBooks",
                column: "UsedBookId");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBookReservations_Status_ExpiresAt",
                table: "UsedBookReservations",
                columns: new[] { "Status", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_UsedBookReservations_StudentUserId_ReservedAt",
                table: "UsedBookReservations",
                columns: new[] { "StudentUserId", "ReservedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_UsedBookReservations_UsedBookId_Status",
                table: "UsedBookReservations",
                columns: new[] { "UsedBookId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedUsedBooks");

            migrationBuilder.DropTable(
                name: "UsedBookReservations");
        }
    }
}

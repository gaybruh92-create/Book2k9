using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookstore2k9.Migrations
{
    /// <inheritdoc />
    public partial class ExpandUsedBooksInspectionAndReserve : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BonusNote",
                table: "UsedBooks",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoverCondition",
                table: "UsedBooks",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ExtraImages",
                table: "UsedBooks",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReserved",
                table: "UsedBooks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PublishYear",
                table: "UsedBooks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RelatedBookId",
                table: "UsedBooks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReservedAt",
                table: "UsedBooks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReservedBy",
                table: "UsedBooks",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WritingLevel",
                table: "UsedBooks",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_UsedBooks_RelatedBookId",
                table: "UsedBooks",
                column: "RelatedBookId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsedBooks_Books_RelatedBookId",
                table: "UsedBooks",
                column: "RelatedBookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsedBooks_Books_RelatedBookId",
                table: "UsedBooks");

            migrationBuilder.DropIndex(
                name: "IX_UsedBooks_RelatedBookId",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "BonusNote",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "CoverCondition",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "ExtraImages",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "IsReserved",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "PublishYear",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "RelatedBookId",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "ReservedAt",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "ReservedBy",
                table: "UsedBooks");

            migrationBuilder.DropColumn(
                name: "WritingLevel",
                table: "UsedBooks");
        }
    }
}

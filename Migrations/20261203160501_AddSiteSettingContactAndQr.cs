using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookstore2k9.Migrations
{
    /// <inheritdoc />
    public partial class AddSiteSettingContactAndQr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactTitle",
                table: "SiteSettings",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FacebookQrImageUrl",
                table: "SiteSettings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookUrl",
                table: "SiteSettings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ZaloQrImageUrl",
                table: "SiteSettings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE SiteSettings
                SET ContactTitle = N'Liên hệ tư vấn 2k9'
                WHERE LTRIM(RTRIM(ContactTitle)) = N'';

                UPDATE SiteSettings
                SET FacebookUrl = FanpageUrl
                WHERE LTRIM(RTRIM(FacebookUrl)) = N'' AND LTRIM(RTRIM(FanpageUrl)) <> N'';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactTitle",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "FacebookQrImageUrl",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "FacebookUrl",
                table: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "ZaloQrImageUrl",
                table: "SiteSettings");
        }
    }
}

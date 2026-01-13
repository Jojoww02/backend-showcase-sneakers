using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendShowcaseSneakers.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleThumbnailBinary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThumbnailUrl",
                table: "Articles");

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailContentType",
                table: "Articles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<byte[]>(
                name: "ThumbnailData",
                table: "Articles",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThumbnailContentType",
                table: "Articles");

            migrationBuilder.DropColumn(
                name: "ThumbnailData",
                table: "Articles");

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailUrl",
                table: "Articles",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }
    }
}

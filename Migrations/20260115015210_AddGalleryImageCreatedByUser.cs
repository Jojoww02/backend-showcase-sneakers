using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendShowcaseSneakers.Migrations
{
    /// <inheritdoc />
    public partial class AddGalleryImageCreatedByUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedByUserId",
                table: "GalleryImages",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GalleryImages_CreatedByUserId",
                table: "GalleryImages",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_GalleryImages_Users_CreatedByUserId",
                table: "GalleryImages",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GalleryImages_Users_CreatedByUserId",
                table: "GalleryImages");

            migrationBuilder.DropIndex(
                name: "IX_GalleryImages_CreatedByUserId",
                table: "GalleryImages");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "GalleryImages");
        }
    }
}

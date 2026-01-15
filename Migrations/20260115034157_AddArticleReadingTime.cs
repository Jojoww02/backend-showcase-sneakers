using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendShowcaseSneakers.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleReadingTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReadingTime",
                table: "Articles",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReadingTime",
                table: "Articles");
        }
    }
}

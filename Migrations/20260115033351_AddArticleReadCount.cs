using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BackendShowcaseSneakers.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleReadCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReadCount",
                table: "Articles",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReadCount",
                table: "Articles");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheNewsToday.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLikesToUserList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Likes",
                table: "NewsItems");

            migrationBuilder.AddColumn<string>(
                name: "LikedByUsers",
                table: "NewsItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LikedByUsers",
                table: "NewsItems");

            migrationBuilder.AddColumn<int>(
                name: "Likes",
                table: "NewsItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}

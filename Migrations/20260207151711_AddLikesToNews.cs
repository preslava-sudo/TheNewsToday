using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TheNewsToday.Migrations
{
    /// <inheritdoc />
    public partial class AddLikesToNews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Likes",
                table: "NewsItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Likes",
                table: "NewsItems");
        }
    }
}

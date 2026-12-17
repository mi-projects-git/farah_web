using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarahProject.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImageUrlinApplicationUSerTapple : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageURl",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageURl",
                table: "AspNetUsers");
        }
    }
}

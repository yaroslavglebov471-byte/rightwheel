using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RightWheel.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveImageUrlAndAddObjectKeyField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "part_images",
                newName: "ObjectKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ObjectKey",
                table: "part_images",
                newName: "ImageUrl");
        }
    }
}

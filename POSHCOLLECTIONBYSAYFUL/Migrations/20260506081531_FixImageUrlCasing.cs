using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POSHCOLLECTIONBYSYFUL.Migrations
{
    /// <inheritdoc />
    public partial class FixImageUrlCasing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Image4url",
                table: "Products",
                newName: "Image4Url");

            migrationBuilder.RenameColumn(
                name: "Image3url",
                table: "Products",
                newName: "Image3Url");

            migrationBuilder.RenameColumn(
                name: "Image2url",
                table: "Products",
                newName: "Image2Url");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Image4Url",
                table: "Products",
                newName: "Image4url");

            migrationBuilder.RenameColumn(
                name: "Image3Url",
                table: "Products",
                newName: "Image3url");

            migrationBuilder.RenameColumn(
                name: "Image2Url",
                table: "Products",
                newName: "Image2url");
        }
    }
}

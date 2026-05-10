using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace POSHCOLLECTIONBYSYFUL.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFootwearAccessoriesSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "ImageUrl", "Name", "Slug" },
                values: new object[,]
                {
                    { 3, "/images/categories/footwear.jpg", "Footwear", "footwear" },
                    { 4, "/images/categories/accessories.jpg", "Accessories", "accessories" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Color", "Description", "Image2Url", "Image3Url", "Image4Url", "ImageUrl", "IsFeatured", "IsNew", "Name", "Price", "Sizes", "Stock", "SubCategory" },
                values: new object[] { 4, 3, "White", "Clean leather court sneaker, built to last.", null, null, null, "/images/products/sneaker-white.jpg", false, true, "Court Sneaker White", 5500m, "39,40,41,42,43,44", 40, null });
        }
    }
}

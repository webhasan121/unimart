using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace unimart.Migrations
{
    /// <inheritdoc />
    public partial class AddProductBrandAndAttributeSelections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BrandId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProductAttributeSelections",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductAttributeValueId = table.Column<int>(type: "int", nullable: false),
                    ProductAttributeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductAttributeSelections", x => new { x.ProductId, x.ProductAttributeValueId });
                    table.ForeignKey(
                        name: "FK_ProductAttributeSelections_ProductAttributeValues_ProductAtt~",
                        column: x => x.ProductAttributeValueId,
                        principalTable: "ProductAttributeValues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductAttributeSelections_ProductAttributes_ProductAttribut~",
                        column: x => x.ProductAttributeId,
                        principalTable: "ProductAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductAttributeSelections_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandId",
                table: "Products",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductAttributeSelections_ProductAttributeId",
                table: "ProductAttributeSelections",
                column: "ProductAttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductAttributeSelections_ProductAttributeValueId",
                table: "ProductAttributeSelections",
                column: "ProductAttributeValueId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products",
                column: "BrandId",
                principalTable: "Brands",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql("""
                UPDATE Products p
                INNER JOIN Brands b ON LOWER(TRIM(b.Name)) = LOWER(TRIM(p.BrandName))
                SET p.BrandId = b.Id
                WHERE p.BrandName IS NOT NULL;
                """);

            migrationBuilder.Sql("""
                INSERT IGNORE INTO ProductAttributeSelections (ProductId, ProductAttributeValueId, ProductAttributeId)
                SELECT p.Id, value.Id, attribute.Id
                FROM Products p
                INNER JOIN ProductAttributes attribute ON LOWER(TRIM(attribute.Name)) = LOWER(TRIM(p.VariationType))
                INNER JOIN ProductAttributeValues value
                    ON value.ProductAttributeId = attribute.Id
                    AND LOWER(TRIM(value.Name)) = LOWER(TRIM(p.VariationValue))
                WHERE p.VariationType IS NOT NULL AND p.VariationValue IS NOT NULL;
                """);

            migrationBuilder.DropColumn(name: "BrandName", table: "Products");
            migrationBuilder.DropColumn(name: "VariationType", table: "Products");
            migrationBuilder.DropColumn(name: "VariationValue", table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products");

            migrationBuilder.DropTable(
                name: "ProductAttributeSelections");

            migrationBuilder.DropIndex(
                name: "IX_Products_BrandId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BrandId",
                table: "Products");

            migrationBuilder.AddColumn<string>(
                name: "BrandName",
                table: "Products",
                type: "varchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VariationType",
                table: "Products",
                type: "varchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VariationValue",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}

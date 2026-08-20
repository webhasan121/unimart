using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace unimart.Migrations
{
    /// <inheritdoc />
    public partial class AddProductTemplateFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowBackorders",
                table: "Products",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "AverageRating",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BundleProductSkus",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ColorSwatches",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ComparisonGroupSkus",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountType",
                table: "Products",
                type: "varchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "No Discount");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountValue",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FrequentlyBoughtSkus",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPhysicalProduct",
                table: "Products",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "KeyHighlights",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MediaUrls",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaKeywords",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MinimumOrderQuantity",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "OfferBanner",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageIncludes",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethods",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductBadges",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuantityInWarehouse",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuantityOnShelf",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ReviewCount",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewVideoUrls",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceBadges",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShippingMessage",
                table: "Products",
                type: "varchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SimilarProductSkus",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecificationRows",
                table: "Products",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StyleOptions",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxClass",
                table: "Products",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "Standard Rate");

            migrationBuilder.AddColumn<string>(
                name: "Template",
                table: "Products",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "Default template");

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

            migrationBuilder.AddColumn<decimal>(
                name: "VatAmount",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE `Products` SET `QuantityOnShelf` = `Stock` WHERE `QuantityOnShelf` = 0 AND `QuantityInWarehouse` = 0 AND `Stock` > 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowBackorders",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "AverageRating",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Barcode",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BundleProductSkus",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ColorSwatches",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ComparisonGroupSkus",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DiscountType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DiscountValue",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "FrequentlyBoughtSkus",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "IsPhysicalProduct",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "KeyHighlights",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MediaUrls",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MetaKeywords",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "MinimumOrderQuantity",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "OfferBanner",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PackageIncludes",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PaymentMethods",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductBadges",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "QuantityInWarehouse",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "QuantityOnShelf",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ReviewCount",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ReviewVideoUrls",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ServiceBadges",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ShippingMessage",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SimilarProductSkus",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SpecificationRows",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "StyleOptions",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "TaxClass",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Template",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "VariationType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "VariationValue",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "VatAmount",
                table: "Products");
        }
    }
}

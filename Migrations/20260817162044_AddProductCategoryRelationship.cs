using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace unimart.Migrations
{
    /// <inheritdoc />
    public partial class AddProductCategoryRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(
                """
                INSERT INTO `Categories`
                    (`Name`, `Slug`, `Description`, `ThumbnailUrl`, `Status`, `Template`,
                     `MetaTitle`, `MetaDescription`, `MetaKeywords`, `AssignmentMethod`,
                     `RuleField`, `RuleOperator`, `RuleValue`, `CreatedAtUtc`, `UpdatedAtUtc`)
                SELECT DISTINCT
                    CASE WHEN TRIM(p.`Category`) = '' THEN 'Uncategorized' ELSE TRIM(p.`Category`) END,
                    CASE
                        WHEN TRIM(p.`Category`) = '' THEN 'uncategorized'
                        ELSE LOWER(REPLACE(TRIM(p.`Category`), ' ', '-'))
                    END,
                    NULL, NULL, 'published', 'Default template', NULL, NULL, NULL,
                    'manual', NULL, NULL, NULL, UTC_TIMESTAMP(6), NULL
                FROM `Products` p
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM `Categories` c
                    WHERE c.`Name` = CASE
                        WHEN TRIM(p.`Category`) = '' THEN 'Uncategorized'
                        ELSE TRIM(p.`Category`)
                    END
                );

                UPDATE `Products` p
                INNER JOIN `Categories` c
                    ON c.`Name` = CASE
                        WHEN TRIM(p.`Category`) = '' THEN 'Uncategorized'
                        ELSE TRIM(p.`Category`)
                    END
                SET p.`CategoryId` = c.`Id`;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Products",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Products",
                type: "varchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE `Products` p
                INNER JOIN `Categories` c ON c.`Id` = p.`CategoryId`
                SET p.`Category` = c.`Name`;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Products");
        }
    }
}

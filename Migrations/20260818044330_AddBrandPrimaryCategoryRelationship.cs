using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace unimart.Migrations
{
    /// <inheritdoc />
    public partial class AddBrandPrimaryCategoryRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PrimaryCategoryId",
                table: "Brands",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE `Brands` b
                INNER JOIN `Categories` c ON c.`Name` = TRIM(b.`PrimaryCategory`)
                SET b.`PrimaryCategoryId` = c.`Id`
                WHERE b.`PrimaryCategory` IS NOT NULL
                  AND TRIM(b.`PrimaryCategory`) <> '';
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Brands_PrimaryCategoryId",
                table: "Brands",
                column: "PrimaryCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Brands_Categories_PrimaryCategoryId",
                table: "Brands",
                column: "PrimaryCategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropColumn(
                name: "PrimaryCategory",
                table: "Brands");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Brands_Categories_PrimaryCategoryId",
                table: "Brands");

            migrationBuilder.DropIndex(
                name: "IX_Brands_PrimaryCategoryId",
                table: "Brands");

            migrationBuilder.AddColumn<string>(
                name: "PrimaryCategory",
                table: "Brands",
                type: "varchar(180)",
                maxLength: 180,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE `Brands` b
                INNER JOIN `Categories` c ON c.`Id` = b.`PrimaryCategoryId`
                SET b.`PrimaryCategory` = c.`Name`;
                """);

            migrationBuilder.DropColumn(
                name: "PrimaryCategoryId",
                table: "Brands");
        }
    }
}

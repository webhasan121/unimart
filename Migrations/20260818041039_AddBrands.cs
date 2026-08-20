using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace unimart.Migrations
{
    /// <inheritdoc />
    public partial class AddBrands : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false),
                    Slug = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    LogoUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    Visibility = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    Website = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    SupportEmail = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: true),
                    Description = table.Column<string>(type: "longtext", nullable: true),
                    VendorCode = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    Country = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true),
                    PrimaryCategory = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    MetaTitle = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: true),
                    MetaDescription = table.Column<string>(type: "longtext", nullable: true),
                    MetaKeywords = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    AssignmentMethod = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    RuleField = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    RuleOperator = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true),
                    RuleValue = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Brands");
        }
    }
}

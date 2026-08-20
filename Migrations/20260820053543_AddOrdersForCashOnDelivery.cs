using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace unimart.Migrations
{
    /// <inheritdoc />
    public partial class AddOrdersForCashOnDelivery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS Orders (
 Id INT NOT NULL AUTO_INCREMENT, OrderNumber VARCHAR(80) NOT NULL, UserId VARCHAR(255) NOT NULL,
 FirstName VARCHAR(120) NOT NULL, LastName VARCHAR(120) NOT NULL, Email VARCHAR(255) NOT NULL,
 Phone VARCHAR(80) NOT NULL, City VARCHAR(120) NOT NULL, Postcode VARCHAR(40) NOT NULL,
 Address VARCHAR(500) NOT NULL, PaymentMethod VARCHAR(40) NOT NULL, Status VARCHAR(40) NOT NULL,
 Subtotal DECIMAL(18,2) NOT NULL, Shipping DECIMAL(18,2) NOT NULL, Total DECIMAL(18,2) NOT NULL,
 CreatedAtUtc DATETIME(6) NOT NULL, PRIMARY KEY (Id), UNIQUE KEY IX_Orders_OrderNumber (OrderNumber),
 KEY IX_Orders_UserId (UserId), CONSTRAINT FK_Orders_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE RESTRICT
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS OrderItems (
 Id INT NOT NULL AUTO_INCREMENT, OrderId INT NOT NULL, ProductId INT NOT NULL,
 ProductName VARCHAR(255) NOT NULL, Sku VARCHAR(80) NOT NULL, ThumbnailUrl VARCHAR(500) NULL,
 Quantity INT NOT NULL, UnitPrice DECIMAL(18,2) NOT NULL, PRIMARY KEY (Id), KEY IX_OrderItems_OrderId (OrderId),
 CONSTRAINT FK_OrderItems_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
) ENGINE=InnoDB;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "OrderItems");
            migrationBuilder.DropTable(name: "Orders");
        }
    }
}

START TRANSACTION;
CREATE TABLE `ProductVariants` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ProductId` int NOT NULL,
    `Sku` varchar(80) NOT NULL,
    `Price` decimal(18,2) NOT NULL,
    `Stock` int NOT NULL,
    `IsActive` tinyint(1) NOT NULL,
    `IsDefault` tinyint(1) NOT NULL,
    `CreatedAtUtc` datetime(6) NOT NULL,
    `UpdatedAtUtc` datetime(6) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_ProductVariants_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Products` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `ProductVariantValues` (
    `ProductVariantId` int NOT NULL,
    `ProductAttributeValueId` int NOT NULL,
    PRIMARY KEY (`ProductVariantId`, `ProductAttributeValueId`),
    CONSTRAINT `FK_ProductVariantValues_ProductAttributeValues_ProductAttribute~` FOREIGN KEY (`ProductAttributeValueId`) REFERENCES `ProductAttributeValues` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ProductVariantValues_ProductVariants_ProductVariantId` FOREIGN KEY (`ProductVariantId`) REFERENCES `ProductVariants` (`Id`) ON DELETE CASCADE
);

CREATE INDEX `IX_ProductVariants_ProductId` ON `ProductVariants` (`ProductId`);

CREATE UNIQUE INDEX `IX_ProductVariants_Sku` ON `ProductVariants` (`Sku`);

CREATE INDEX `IX_ProductVariantValues_ProductAttributeValueId` ON `ProductVariantValues` (`ProductAttributeValueId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260818061408_AddProductVariants', '10.0.11');

COMMIT;


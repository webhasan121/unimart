START TRANSACTION;
ALTER TABLE `Products` ADD `BrandId` int NULL;

CREATE TABLE `ProductAttributeSelections` (
    `ProductId` int NOT NULL,
    `ProductAttributeValueId` int NOT NULL,
    `ProductAttributeId` int NOT NULL,
    PRIMARY KEY (`ProductId`, `ProductAttributeValueId`),
    CONSTRAINT `FK_ProductAttributeSelections_ProductAttributeValues_ProductAtt~` FOREIGN KEY (`ProductAttributeValueId`) REFERENCES `ProductAttributeValues` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ProductAttributeSelections_ProductAttributes_ProductAttribut~` FOREIGN KEY (`ProductAttributeId`) REFERENCES `ProductAttributes` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ProductAttributeSelections_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Products` (`Id`) ON DELETE CASCADE
);

CREATE INDEX `IX_Products_BrandId` ON `Products` (`BrandId`);

CREATE INDEX `IX_ProductAttributeSelections_ProductAttributeId` ON `ProductAttributeSelections` (`ProductAttributeId`);

CREATE INDEX `IX_ProductAttributeSelections_ProductAttributeValueId` ON `ProductAttributeSelections` (`ProductAttributeValueId`);

ALTER TABLE `Products` ADD CONSTRAINT `FK_Products_Brands_BrandId` FOREIGN KEY (`BrandId`) REFERENCES `Brands` (`Id`) ON DELETE RESTRICT;

UPDATE Products p
INNER JOIN Brands b ON LOWER(TRIM(b.Name)) = LOWER(TRIM(p.BrandName))
SET p.BrandId = b.Id
WHERE p.BrandName IS NOT NULL;

INSERT IGNORE INTO ProductAttributeSelections (ProductId, ProductAttributeValueId, ProductAttributeId)
SELECT p.Id, value.Id, attribute.Id
FROM Products p
INNER JOIN ProductAttributes attribute ON LOWER(TRIM(attribute.Name)) = LOWER(TRIM(p.VariationType))
INNER JOIN ProductAttributeValues value
    ON value.ProductAttributeId = attribute.Id
    AND LOWER(TRIM(value.Name)) = LOWER(TRIM(p.VariationValue))
WHERE p.VariationType IS NOT NULL AND p.VariationValue IS NOT NULL;

ALTER TABLE `Products` DROP COLUMN `BrandName`;

ALTER TABLE `Products` DROP COLUMN `VariationType`;

ALTER TABLE `Products` DROP COLUMN `VariationValue`;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260818054149_AddProductBrandAndAttributeSelections', '10.0.11');

COMMIT;


START TRANSACTION;
ALTER TABLE `Brands` ADD `PrimaryCategoryId` int NULL;

UPDATE `Brands` b
INNER JOIN `Categories` c ON c.`Name` = TRIM(b.`PrimaryCategory`)
SET b.`PrimaryCategoryId` = c.`Id`
WHERE b.`PrimaryCategory` IS NOT NULL
  AND TRIM(b.`PrimaryCategory`) <> '';

CREATE INDEX `IX_Brands_PrimaryCategoryId` ON `Brands` (`PrimaryCategoryId`);

ALTER TABLE `Brands` ADD CONSTRAINT `FK_Brands_Categories_PrimaryCategoryId` FOREIGN KEY (`PrimaryCategoryId`) REFERENCES `Categories` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `Brands` DROP COLUMN `PrimaryCategory`;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260818044330_AddBrandPrimaryCategoryRelationship', '10.0.11');

COMMIT;


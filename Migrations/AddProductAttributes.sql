START TRANSACTION;
CREATE TABLE `ProductAttributes` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(180) NOT NULL,
    `DisplayType` varchar(40) NOT NULL,
    `Description` longtext NULL,
    `Status` varchar(40) NOT NULL,
    `ShowInStorefrontFilters` tinyint(1) NOT NULL,
    `CreatedAtUtc` datetime(6) NOT NULL,
    `UpdatedAtUtc` datetime(6) NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `ProductAttributeValues` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ProductAttributeId` int NOT NULL,
    `Name` varchar(180) NOT NULL,
    `SortOrder` int NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_ProductAttributeValues_ProductAttributes_ProductAttributeId` FOREIGN KEY (`ProductAttributeId`) REFERENCES `ProductAttributes` (`Id`) ON DELETE CASCADE
);

CREATE INDEX `IX_ProductAttributeValues_ProductAttributeId` ON `ProductAttributeValues` (`ProductAttributeId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260818051749_AddProductAttributes', '10.0.11');

COMMIT;


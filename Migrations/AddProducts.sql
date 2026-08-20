START TRANSACTION;
CREATE TABLE `Products` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(180) NOT NULL,
    `Sku` varchar(80) NOT NULL,
    `Category` varchar(120) NOT NULL,
    `BrandName` varchar(120) NULL,
    `Description` longtext NULL,
    `ShortSummary` longtext NULL,
    `Price` decimal(18,2) NOT NULL,
    `CompareAtPrice` decimal(18,2) NULL,
    `Stock` int NOT NULL,
    `Status` varchar(40) NOT NULL,
    `ThumbnailUrl` varchar(500) NULL,
    `Tags` varchar(500) NULL,
    `MetaTitle` varchar(180) NULL,
    `MetaDescription` longtext NULL,
    `CreatedAtUtc` datetime(6) NOT NULL,
    `UpdatedAtUtc` datetime(6) NULL,
    PRIMARY KEY (`Id`)
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260816024701_AddProducts', '10.0.11');

COMMIT;


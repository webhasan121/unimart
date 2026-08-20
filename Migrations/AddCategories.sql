START TRANSACTION;

CREATE TABLE `Categories` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(180) NOT NULL,
    `Slug` varchar(200) NOT NULL,
    `Description` longtext NULL,
    `ThumbnailUrl` varchar(500) NULL,
    `Status` varchar(40) NOT NULL,
    `Template` varchar(80) NOT NULL,
    `MetaTitle` varchar(180) NULL,
    `MetaDescription` longtext NULL,
    `MetaKeywords` varchar(500) NULL,
    `AssignmentMethod` varchar(40) NOT NULL,
    `RuleField` varchar(80) NULL,
    `RuleOperator` varchar(40) NULL,
    `RuleValue` varchar(500) NULL,
    `CreatedAtUtc` datetime(6) NOT NULL,
    `UpdatedAtUtc` datetime(6) NULL,
    PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260817151513_AddCategories', '10.0.11');

COMMIT;

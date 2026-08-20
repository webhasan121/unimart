START TRANSACTION;

ALTER TABLE `Products` ADD `CategoryId` int NULL;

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

ALTER TABLE `Products` MODIFY `CategoryId` int NOT NULL;
CREATE INDEX `IX_Products_CategoryId` ON `Products` (`CategoryId`);
ALTER TABLE `Products`
    ADD CONSTRAINT `FK_Products_Categories_CategoryId`
    FOREIGN KEY (`CategoryId`) REFERENCES `Categories` (`Id`) ON DELETE RESTRICT;
ALTER TABLE `Products` DROP COLUMN `Category`;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260817162044_AddProductCategoryRelationship', '10.0.11');

COMMIT;

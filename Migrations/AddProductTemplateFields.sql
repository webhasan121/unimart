START TRANSACTION;
ALTER TABLE `Products` ADD `AllowBackorders` tinyint(1) NOT NULL DEFAULT FALSE;

ALTER TABLE `Products` ADD `AverageRating` decimal(18,2) NULL;

ALTER TABLE `Products` ADD `Barcode` varchar(80) NOT NULL DEFAULT '';

ALTER TABLE `Products` ADD `BundleProductSkus` longtext NULL;

ALTER TABLE `Products` ADD `ColorSwatches` varchar(500) NULL;

ALTER TABLE `Products` ADD `ComparisonGroupSkus` longtext NULL;

ALTER TABLE `Products` ADD `DiscountType` varchar(40) NOT NULL DEFAULT 'No Discount';

ALTER TABLE `Products` ADD `DiscountValue` decimal(18,2) NULL;

ALTER TABLE `Products` ADD `FrequentlyBoughtSkus` longtext NULL;

ALTER TABLE `Products` ADD `IsPhysicalProduct` tinyint(1) NOT NULL DEFAULT TRUE;

ALTER TABLE `Products` ADD `KeyHighlights` longtext NULL;

ALTER TABLE `Products` ADD `MediaUrls` longtext NULL;

ALTER TABLE `Products` ADD `MetaKeywords` varchar(500) NULL;

ALTER TABLE `Products` ADD `MinimumOrderQuantity` int NOT NULL DEFAULT 1;

ALTER TABLE `Products` ADD `OfferBanner` varchar(500) NULL;

ALTER TABLE `Products` ADD `PackageIncludes` longtext NULL;

ALTER TABLE `Products` ADD `PaymentMethods` varchar(500) NULL;

ALTER TABLE `Products` ADD `ProductBadges` varchar(500) NULL;

ALTER TABLE `Products` ADD `QuantityInWarehouse` int NOT NULL DEFAULT 0;

ALTER TABLE `Products` ADD `QuantityOnShelf` int NOT NULL DEFAULT 0;

ALTER TABLE `Products` ADD `ReviewCount` int NULL;

ALTER TABLE `Products` ADD `ReviewVideoUrls` longtext NULL;

ALTER TABLE `Products` ADD `ServiceBadges` varchar(500) NULL;

ALTER TABLE `Products` ADD `ShippingMessage` varchar(250) NULL;

ALTER TABLE `Products` ADD `SimilarProductSkus` longtext NULL;

ALTER TABLE `Products` ADD `SpecificationRows` longtext NULL;

ALTER TABLE `Products` ADD `StyleOptions` varchar(500) NULL;

ALTER TABLE `Products` ADD `TaxClass` varchar(80) NOT NULL DEFAULT 'Standard Rate';

ALTER TABLE `Products` ADD `Template` varchar(80) NOT NULL DEFAULT 'Default template';

ALTER TABLE `Products` ADD `VariationType` varchar(80) NULL;

ALTER TABLE `Products` ADD `VariationValue` varchar(500) NULL;

ALTER TABLE `Products` ADD `VatAmount` decimal(18,2) NULL;

UPDATE `Products` SET `QuantityOnShelf` = `Stock` WHERE `QuantityOnShelf` = 0 AND `QuantityInWarehouse` = 0 AND `Stock` > 0;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260816030113_AddProductTemplateFields', '10.0.11');

COMMIT;


INSERT INTO Brands
    (Name, Slug, LogoUrl, Status, Visibility, Website, SupportEmail, Description, VendorCode, Country,
     PrimaryCategoryId, SortOrder, MetaTitle, MetaDescription, MetaKeywords, AssignmentMethod,
     RuleField, RuleOperator, RuleValue, CreatedAtUtc, UpdatedAtUtc)
SELECT seed.Name, seed.Slug, NULL, 'published', 'featured', seed.Website, seed.SupportEmail,
       seed.Description, seed.VendorCode, seed.Country, category.Id, seed.SortOrder,
       CONCAT(seed.Name, ' | Unimart'), seed.Description, CONCAT(seed.Slug, ', brand'), 'manual', NULL, NULL, NULL,
       UTC_TIMESTAMP(6), NULL
FROM (
    SELECT 'Samsung' Name, 'samsung' Slug, 'https://www.samsung.com' Website, 'support@samsung.com' SupportEmail, 'Consumer electronics, smartphones, televisions, and home appliances.' Description, 'BR-SAM' VendorCode, 'South Korea' Country, 'electronics' CategorySlug, 10 SortOrder, 'electronics, smartphones, appliances'
    UNION ALL SELECT 'Apple', 'apple', 'https://www.apple.com', 'support@apple.com', 'Premium smartphones, computers, tablets, wearables, and accessories.', 'BR-APL', 'United States', 'electronics', 20, 'apple, iphone, mac, ipad, electronics'
    UNION ALL SELECT 'Sony', 'sony', 'https://www.sony.com', 'support@sony.com', 'Audio, cameras, televisions, gaming, and entertainment electronics.', 'BR-SON', 'Japan', 'electronics', 30, 'sony, audio, camera, gaming'
    UNION ALL SELECT 'Nike', 'nike', 'https://www.nike.com', 'support@nike.com', 'Performance footwear, sportswear, and athletic equipment.', 'BR-NIK', 'United States', 'sports-outdoors', 40, 'nike, sportswear, shoes, fitness'
    UNION ALL SELECT 'Adidas', 'adidas', 'https://www.adidas.com', 'support@adidas.com', 'Sports shoes, apparel, accessories, and active lifestyle products.', 'BR-ADI', 'Germany', 'sports-outdoors', 50, 'adidas, sports, footwear, activewear'
    UNION ALL SELECT 'Nestle', 'nestle', 'https://www.nestle.com', 'support@nestle.com', 'Food, beverages, coffee, nutrition, and everyday grocery products.', 'BR-NES', 'Switzerland', 'groceries-food', 60, 'nestle, food, coffee, beverages'
    UNION ALL SELECT 'Unilever', 'unilever', 'https://www.unilever.com', 'support@unilever.com', 'Beauty, personal care, home care, and consumer wellness products.', 'BR-UNI', 'United Kingdom', 'beauty-personal-care', 70, 'unilever, beauty, personal care, home care'
    UNION ALL SELECT 'L''Oréal', 'loreal', 'https://www.loreal.com', 'contact@loreal.com', 'Skincare, cosmetics, hair care, and beauty products.', 'BR-LOR', 'France', 'beauty-personal-care', 80, 'loreal, cosmetics, skincare, beauty'
    UNION ALL SELECT 'IKEA', 'ikea', 'https://www.ikea.com', 'support@ikea.com', 'Furniture, home furnishings, lighting, and household solutions.', 'BR-IKE', 'Sweden', 'home-living', 90, 'ikea, furniture, home, decor'
    UNION ALL SELECT 'Pampers', 'pampers', 'https://www.pampers.com', 'support@pampers.com', 'Baby diapers, wipes, and infant care essentials.', 'BR-PAM', 'United States', 'baby-kids', 100, 'pampers, baby, diapers, infant care'
    UNION ALL SELECT 'Canon', 'canon', 'https://www.canon.com', 'support@canon.com', 'Cameras, lenses, printers, and imaging accessories.', 'BR-CAN', 'Japan', 'electronics', 110, 'canon, camera, printer, imaging'
    UNION ALL SELECT 'Whiskas', 'whiskas', 'https://www.whiskas.com', 'support@whiskas.com', 'Complete nutrition and treats for cats and kittens.', 'BR-WHI', 'United States', 'pet-supplies', 120, 'whiskas, cat food, pet supplies'
) AS seed
INNER JOIN Categories category ON category.Slug = seed.CategorySlug
WHERE NOT EXISTS (SELECT 1 FROM Brands brand WHERE brand.Slug = seed.Slug);

INSERT INTO Categories
    (Name, Slug, Description, ThumbnailUrl, Status, Template, MetaTitle, MetaDescription, MetaKeywords,
     AssignmentMethod, RuleField, RuleOperator, RuleValue, CreatedAtUtc, UpdatedAtUtc)
SELECT seed.Name, seed.Slug, seed.Description, seed.ThumbnailUrl, 'published', 'Default template',
       CONCAT(seed.Name, ' | Unimart'), seed.Description, seed.Keywords,
       'manual', NULL, NULL, NULL, UTC_TIMESTAMP(6), NULL
FROM (
    SELECT 'Electronics' Name, 'electronics' Slug, 'Smartphones, computers, audio devices, accessories, and consumer electronics.' Description, '/admin/assets/images/catagory-img/cat-bg-headphones-01.webp' ThumbnailUrl, 'electronics, smartphones, computers, audio' Keywords
    UNION ALL SELECT 'Fashion & Apparel', 'fashion-apparel', 'Clothing, footwear, bags, watches, and fashion accessories for every style.', '/admin/assets/images/catagory-img/cat-img-shoe-a-01.webp', 'fashion, clothing, shoes, accessories'
    UNION ALL SELECT 'Home & Living', 'home-living', 'Furniture, home décor, lighting, kitchenware, and everyday household essentials.', '/admin/assets/images/catagory-img/cat-transp-img-01.webp', 'home, furniture, decor, kitchen'
    UNION ALL SELECT 'Beauty & Personal Care', 'beauty-personal-care', 'Skincare, makeup, hair care, fragrances, and personal grooming products.', '/admin/assets/images/catagory-img/cat-transp-img-02.webp', 'beauty, skincare, makeup, personal care'
    UNION ALL SELECT 'Groceries & Food', 'groceries-food', 'Fresh groceries, pantry essentials, beverages, snacks, and organic foods.', '/admin/assets/images/products/organic-food-a-01.webp', 'groceries, food, beverages, organic'
    UNION ALL SELECT 'Sports & Outdoors', 'sports-outdoors', 'Fitness equipment, sportswear, outdoor gear, and active lifestyle essentials.', '/admin/assets/images/catagory-img/cat-transp-img-06.webp', 'sports, fitness, outdoor, activewear'
    UNION ALL SELECT 'Baby & Kids', 'baby-kids', 'Baby care, toys, children clothing, school supplies, and nursery essentials.', '/admin/assets/images/catagory-img/cat-transp-img-07.webp', 'baby, kids, toys, children'
    UNION ALL SELECT 'Health & Wellness', 'health-wellness', 'Health care, supplements, wellness products, and medical essentials.', '/admin/assets/images/catagory-img/cat-transp-img-08.webp', 'health, wellness, supplements, medical'
    UNION ALL SELECT 'Automotive', 'automotive', 'Vehicle accessories, maintenance tools, car care, and automotive electronics.', '/admin/assets/images/catagory-img/cat-transp-img-09.webp', 'automotive, car accessories, vehicle care'
    UNION ALL SELECT 'Books & Stationery', 'books-stationery', 'Books, notebooks, writing tools, office products, and creative supplies.', '/admin/assets/images/catagory-img/cat-transp-img-10.webp', 'books, stationery, office, writing'
    UNION ALL SELECT 'Pet Supplies', 'pet-supplies', 'Pet food, grooming products, toys, bedding, and animal care essentials.', '/admin/assets/images/catagory-img/cat-transp-img-11.webp', 'pets, pet food, grooming, animal care'
    UNION ALL SELECT 'Bakery & Beverages', 'bakery-beverages', 'Fresh bakery items, coffee, tea, juices, and everyday refreshments.', '/admin/assets/images/products/bakery-product-img-02.webp', 'bakery, coffee, tea, beverages'
) AS seed
WHERE NOT EXISTS (SELECT 1 FROM Categories category WHERE category.Slug = seed.Slug);

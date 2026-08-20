using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Unimart.Data;
using Unimart.Infrastructure;
using Unimart.Models;
using Unimart.Security;
using Unimart.Services.Admin.Auth;
using Unimart.Services.Admin.Attributes;
using Unimart.Services.Admin.Categories;
using Unimart.Services.Admin.Brands;
using Unimart.Services.Admin.Products;
using Unimart.Services.Admin.Roles;
using Unimart.Services.Admin.Uploads;
using Unimart.Services.Admin.Users;

var builder = WebApplication.CreateBuilder(args);

var dataProtection = builder.Services
    .AddDataProtection()
    .SetApplicationName("Unimart");

if (builder.Environment.IsProduction())
{
    var certificatePath =
        builder.Configuration["DataProtection:CertificatePath"];

    var certificatePassword =
        builder.Configuration["DataProtection:CertificatePassword"];

    if (string.IsNullOrWhiteSpace(certificatePath) ||
        string.IsNullOrWhiteSpace(certificatePassword))
    {
        throw new InvalidOperationException(
            "Data Protection certificate configuration is missing.");
    }

    var certificate = X509CertificateLoader.LoadPkcs12FromFile(
        certificatePath,
        certificatePassword,
        X509KeyStorageFlags.EphemeralKeySet);

    dataProtection
        .PersistKeysToFileSystem(
            new DirectoryInfo("/var/lib/unimart/dpkeys"))
        .ProtectKeysWithCertificate(certificate);
}

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "server=localhost;port=3306;database=unimart_db;user=root;password=;";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/admin/signin";
    options.LogoutPath = "/admin/logout";
    options.AccessDeniedPath = "/admin/access-denied";
});

builder.Services.AddAuthorization(options =>
{
    foreach (var permission in PermissionConstants.All)
    {
        options.AddPolicy(permission.Value, policy =>
            policy.RequireClaim(PermissionConstants.ClaimType, permission.Value));
    }
});

builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IAdminAttributeService, AdminAttributeService>();
builder.Services.AddScoped<IAdminCategoryService, AdminCategoryService>();
builder.Services.AddScoped<IAdminBrandService, AdminBrandService>();
builder.Services.AddScoped<IAdminProductService, AdminProductService>();
builder.Services.AddScoped<IAdminRoleService, AdminRoleService>();
builder.Services.AddScoped<IAdminFileUploadService, AdminFileUploadService>();
builder.Services.AddScoped<IAdminUserService, AdminUserService>();

builder.Services
    .AddControllersWithViews(options =>
    {
        options.Conventions.Add(new AdminAuthorizeConvention());
    })
    .AddRazorOptions(options =>
    {
        options.ViewLocationFormats.Add("/Views/Admin/{1}/{0}.cshtml");
    });

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    await IdentitySeedData.SeedAsync(scope.ServiceProvider, app.Configuration);
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS Carts (
    Id INT NOT NULL AUTO_INCREMENT,
    UserId VARCHAR(255) NOT NULL,
    CreatedAtUtc DATETIME(6) NOT NULL,
    UpdatedAtUtc DATETIME(6) NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY IX_Carts_UserId (UserId),
    CONSTRAINT FK_Carts_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES AspNetUsers (Id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS CartItems (
    Id INT NOT NULL AUTO_INCREMENT,
    CartId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    CreatedAtUtc DATETIME(6) NOT NULL,
    UpdatedAtUtc DATETIME(6) NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY IX_CartItems_CartId_ProductId (CartId, ProductId),
    KEY IX_CartItems_ProductId (ProductId),
    CONSTRAINT FK_CartItems_Carts_CartId FOREIGN KEY (CartId) REFERENCES Carts (Id) ON DELETE CASCADE,
    CONSTRAINT FK_CartItems_Products_ProductId FOREIGN KEY (ProductId) REFERENCES Products (Id) ON DELETE RESTRICT
) ENGINE=InnoDB;");
    await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS Orders (
 Id INT NOT NULL AUTO_INCREMENT, OrderNumber VARCHAR(80) NOT NULL, UserId VARCHAR(255) NOT NULL,
 FirstName VARCHAR(120) NOT NULL, LastName VARCHAR(120) NOT NULL, Email VARCHAR(255) NOT NULL,
 Phone VARCHAR(80) NOT NULL, City VARCHAR(120) NOT NULL, Postcode VARCHAR(40) NOT NULL,
 Address VARCHAR(500) NOT NULL, PaymentMethod VARCHAR(40) NOT NULL, Status VARCHAR(40) NOT NULL,
 Subtotal DECIMAL(18,2) NOT NULL, Shipping DECIMAL(18,2) NOT NULL, Total DECIMAL(18,2) NOT NULL,
 CreatedAtUtc DATETIME(6) NOT NULL, PRIMARY KEY (Id), UNIQUE KEY IX_Orders_OrderNumber (OrderNumber),
 KEY IX_Orders_UserId (UserId), CONSTRAINT FK_Orders_AspNetUsers_UserId FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id) ON DELETE RESTRICT
) ENGINE=InnoDB;
CREATE TABLE IF NOT EXISTS OrderItems (
 Id INT NOT NULL AUTO_INCREMENT, OrderId INT NOT NULL, ProductId INT NOT NULL,
 ProductName VARCHAR(255) NOT NULL, Sku VARCHAR(80) NOT NULL, ThumbnailUrl VARCHAR(500) NULL,
 Quantity INT NOT NULL, UnitPrice DECIMAL(18,2) NOT NULL, PRIMARY KEY (Id), KEY IX_OrderItems_OrderId (OrderId),
 CONSTRAINT FK_OrderItems_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE
) ENGINE=InnoDB;");
}

app.Run();


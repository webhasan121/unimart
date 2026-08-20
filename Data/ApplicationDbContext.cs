using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Unimart.Models;

namespace Unimart.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<ProductAttribute> ProductAttributes => Set<ProductAttribute>();
    public DbSet<ProductAttributeValue> ProductAttributeValues => Set<ProductAttributeValue>();
    public DbSet<ProductAttributeSelection> ProductAttributeSelections => Set<ProductAttributeSelection>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductVariantValue> ProductVariantValues => Set<ProductVariantValue>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>()
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Product>()
            .HasOne(product => product.Brand).WithMany(brand => brand.Products)
            .HasForeignKey(product => product.BrandId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ProductAttributeSelection>().HasKey(selection => new { selection.ProductId, selection.ProductAttributeValueId });
        builder.Entity<ProductAttributeSelection>().HasOne(selection => selection.Product).WithMany(product => product.AttributeSelections).HasForeignKey(selection => selection.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ProductAttributeSelection>().HasOne(selection => selection.ProductAttribute).WithMany(attribute => attribute.ProductSelections).HasForeignKey(selection => selection.ProductAttributeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ProductAttributeSelection>().HasOne(selection => selection.ProductAttributeValue).WithMany(value => value.ProductSelections).HasForeignKey(selection => selection.ProductAttributeValueId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ProductVariant>().HasIndex(variant => variant.Sku).IsUnique();
        builder.Entity<ProductVariant>().HasOne(variant => variant.Product).WithMany(product => product.Variants).HasForeignKey(variant => variant.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ProductVariantValue>().HasKey(value => new { value.ProductVariantId, value.ProductAttributeValueId });
        builder.Entity<ProductVariantValue>().HasOne(value => value.ProductVariant).WithMany(variant => variant.Values).HasForeignKey(value => value.ProductVariantId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ProductVariantValue>().HasOne(value => value.ProductAttributeValue).WithMany(attributeValue => attributeValue.VariantValues).HasForeignKey(value => value.ProductAttributeValueId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Brand>()
            .HasOne(brand => brand.PrimaryCategory)
            .WithMany(category => category.Brands)
            .HasForeignKey(brand => brand.PrimaryCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ProductAttributeValue>()
            .HasOne(value => value.ProductAttribute)
            .WithMany(attribute => attribute.Values)
            .HasForeignKey(value => value.ProductAttributeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Cart>().HasIndex(cart => cart.UserId).IsUnique();
        builder.Entity<Cart>().HasOne(cart => cart.User).WithMany().HasForeignKey(cart => cart.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CartItem>().HasIndex(item => new { item.CartId, item.ProductId }).IsUnique();
        builder.Entity<CartItem>().HasOne(item => item.Cart).WithMany(cart => cart.Items).HasForeignKey(item => item.CartId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CartItem>().HasOne(item => item.Product).WithMany().HasForeignKey(item => item.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<CartItem>().Property(item => item.UnitPrice).HasPrecision(18, 2);
        builder.Entity<Order>().HasIndex(order => order.OrderNumber).IsUnique();
        builder.Entity<Order>().HasOne(order => order.User).WithMany().HasForeignKey(order => order.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Order>().Property(order => order.Subtotal).HasPrecision(18, 2);
        builder.Entity<Order>().Property(order => order.Shipping).HasPrecision(18, 2);
        builder.Entity<Order>().Property(order => order.Total).HasPrecision(18, 2);
        builder.Entity<OrderItem>().HasOne(item => item.Order).WithMany(order => order.Items).HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<OrderItem>().Property(item => item.UnitPrice).HasPrecision(18, 2);
    }
}

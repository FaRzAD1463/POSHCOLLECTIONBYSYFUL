using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<DiscountCode> DiscountCodes { get; set; }
        public DbSet<SliderImage> SliderImages { get; set; }

        public DbSet<BoutiqueMedia> BoutiqueMedia { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ── Decimal precision ──
            builder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            builder.Entity<Order>().Property(o => o.Total).HasPrecision(18, 2);
            builder.Entity<OrderItem>().Property(o => o.UnitPrice).HasPrecision(18, 2);

            // ── Performance indexes ──
            // CartItems queried by SessionId on every page load.
            builder.Entity<CartItem>()
                .HasIndex(c => c.SessionId)
                .HasDatabaseName("IX_CartItems_SessionId");

            // Orders queried by UserId on every order history / detail page.
            builder.Entity<Order>()
                .HasIndex(o => o.UserId)
                .HasDatabaseName("IX_Orders_UserId");

            // DiscountCodes queried by Code on every checkout.
            // Unique constraint also prevents duplicate codes.
            builder.Entity<DiscountCode>()
                .HasIndex(d => d.Code)
                .IsUnique()
                .HasDatabaseName("IX_DiscountCodes_Code");

            // ── Seed Categories ──
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Men", Slug = "men", ImageUrl = "/images/categories/men.jpg" },
                new Category { Id = 2, Name = "Women", Slug = "women", ImageUrl = "/images/categories/women.jpg" }
            );

            // ── Seed Products ──
            builder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Classic Polo White",
                    Description = "Timeless pique polo in premium cotton with embroidered logo.",
                    Price = 2500,
                    ImageUrl = "/images/products/polo-white.jpg",
                    Color = "White",
                    Sizes = "S,M,L,XL",
                    IsNew = true,
                    IsFeatured = true,
                    Stock = 50,
                    CategoryId = 1
                },
                new Product
                {
                    Id = 2,
                    Name = "Navy Slim Polo",
                    Description = "Slim-fit polo with signature croc embroidery.",
                    Price = 2700,
                    ImageUrl = "/images/products/black-panjabi premium.JPG",
                    Color = "Navy",
                    Sizes = "S,M,L,XL",
                    IsNew = false,
                    IsFeatured = true,
                    Stock = 35,
                    CategoryId = 1
                },
                new Product
                {
                    Id = 3,
                    Name = "Floral Summer Dress",
                    Description = "Light floral dress crafted for warm days.",
                    Price = 3200,
                    ImageUrl = "/images/products/dress-floral.jpg",
                    Color = "Multicolor",
                    Sizes = "XS,S,M,L",
                    IsNew = true,
                    IsFeatured = true,
                    Stock = 20,
                    CategoryId = 2
                }
            );
        }
    }
}
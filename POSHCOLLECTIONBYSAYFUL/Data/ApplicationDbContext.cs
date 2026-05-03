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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ── Fix decimal precision warnings ──
            builder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            builder.Entity<Order>().Property(o => o.Total).HasPrecision(18, 2);
            builder.Entity<OrderItem>().Property(o => o.UnitPrice).HasPrecision(18, 2);

            // ── Seed Roles ──
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = "role-admin-001", Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Id = "role-customer-001", Name = "Customer", NormalizedName = "CUSTOMER" }
            );

            // ── Seed Admin User ──
            var hasher = new PasswordHasher<ApplicationUser>();
            var adminUser = new ApplicationUser
            {
                Id = "admin-user-001",
                UserName = "admin@poshcollection.com",
                NormalizedUserName = "ADMIN@POSHCOLLECTION.COM",
                Email = "admin@poshcollection.com",
                NormalizedEmail = "ADMIN@POSHCOLLECTION.COM",
                EmailConfirmed = true,
                FirstName = "Syful",
                LastName = "Admin",
                SecurityStamp = "static-security-stamp-001"
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123");

            builder.Entity<ApplicationUser>().HasData(adminUser);

            // ── Assign Admin Role ──
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = "role-admin-001",
                UserId = "admin-user-001"
            });

            // ── Seed Categories ──
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Men", Slug = "men", ImageUrl = "/images/categories/men.jpg" },
                new Category { Id = 2, Name = "Women", Slug = "women", ImageUrl = "/images/categories/women.jpg" },
                new Category { Id = 3, Name = "Footwear", Slug = "footwear", ImageUrl = "/images/categories/footwear.jpg" },
                new Category { Id = 4, Name = "Accessories", Slug = "accessories", ImageUrl = "/images/categories/accessories.jpg" }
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
                },
                new Product
                {
                    Id = 4,
                    Name = "Court Sneaker White",
                    Description = "Clean leather court sneaker, built to last.",
                    Price = 5500,
                    ImageUrl = "/images/products/sneaker-white.jpg",
                    Color = "White",
                    Sizes = "39,40,41,42,43,44",
                    IsNew = true,
                    IsFeatured = false,
                    Stock = 40,
                    CategoryId = 3
                }
            );
        }
    }
}
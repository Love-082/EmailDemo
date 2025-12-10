using EmailDemo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmailDemo.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure optional one-to-many relationship between Product and ProductImage
            modelBuilder.Entity<Product>()
                .HasMany(p => p.ProductImages)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.FkProductId)
                .OnDelete(DeleteBehavior.SetNull);  // Delete sets FkProductId to NULL

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.PkProductId); // Primary Key

                // Make ProductId auto-incrementing (Identity)
                entity.Property(e => e.PkProductId).ValueGeneratedOnAdd();

                // Optional: Add an index for ProductId (redundant since it's the PK but for clarity)
                entity.HasIndex(e => e.PkProductId).IsUnique();
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

                // Seed the Product table with initial data
                entity.HasData(
                    new Product { PkProductId = 1, Description = "Official Soccer Ball", Price = 19.99M },
                    new Product { PkProductId = 2, Description = "Soccer Cleats - Men's", Price = 29.99M },
                    new Product { PkProductId = 3, Description = "Youth Soccer Jersey", Price = 39.99M },
                    new Product { PkProductId = 4, Description = "Soccer Goal Net", Price = 49.99M },
                    new Product { PkProductId = 5, Description = "Training Cones Set", Price = 59.99M },
                    new Product { PkProductId = 6, Description = "Soccer Goalkeeper Gloves", Price = 69.99M },
                    new Product { PkProductId = 7, Description = "Soccer Shin Guards", Price = 79.99M },
                    new Product { PkProductId = 8, Description = "Soccer Training Bibs", Price = 89.99M },
                    new Product { PkProductId = 9, Description = "Soccer Coaching Clipboard", Price = 99.99M },
                    new Product { PkProductId = 10, Description = "Soccer Agility Ladder", Price = 109.99M }
                );
            });

            // Seed Roles
            modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole { Id = "ad", Name = "Admin", NormalizedName = "ADMIN" },
                                                        new IdentityRole { Id = "ma", Name = "Manager", NormalizedName = "MANAGER" },
                                                        new IdentityRole { Id = "cu", Name = "Customer", NormalizedName = "CUSTOMER" });
        }
    }
}

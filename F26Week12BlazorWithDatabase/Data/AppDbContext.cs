using Microsoft.EntityFrameworkCore;
using F26Week12BlazorWithDatabase.Models;

namespace F26Week12BlazorWithDatabase.Data
{
    public class AppDbContext : DbContext
    {
        // constructor
        // for connection
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        // entity sets
        // DbSet<> properties
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }


        // data seeding
        //override the OnModelCreating method
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Electronics" },
                new Category { CategoryId = 2, CategoryName = "Appliances" },
                new Category { CategoryId = 3, CategoryName = "Clothing" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Laptop", Price = 1200, CategoryId = 1 },
                new Product { ProductId = 2, ProductName = "Tablet", Price = 600, CategoryId = 1 },
                new Product { ProductId = 3, ProductName = "Dishwasher", Price = 800, CategoryId = 2 },
                new Product { ProductId = 4, ProductName = "Jacket", Price = 120, CategoryId = 3 },
                new Product { ProductId = 5, ProductName = "Jeans", Price = 50, CategoryId = 3 }
            );
        }
    }
}

using Microsoft.EntityFrameworkCore;
using CoffeeShop.Models;

namespace CoffeeShop.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed data cho Category
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Cà phê pha máy" },
                new Category { Id = 2, Name = "Cà phê truyền thống" },
                new Category { Id = 3, Name = "Trà trái cây" }
            );
        }
    }
}

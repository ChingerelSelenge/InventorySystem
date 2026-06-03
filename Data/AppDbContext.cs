using Microsoft.EntityFrameworkCore;
using InventorySystem.Models;

namespace InventorySystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Хоол хүнс", Description = "Хүнсний болон ундааны бүтээгдэхүүнүүд" },
                new Category { Id = 2, Name = "Электроник", Description = "Цахилгаан болон электрон бараа бүтээгдэхүүн" },
                new Category { Id = 3, Name = "Бичиг хэрэг", Description = "Оффис болон сургалтын хэрэглэгдэхүүн" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Дэвтэр A4",
                    Price = 2500,
                    StockQuantity = 100,
                    CategoryId = 3,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Id = 2,
                    Name = "Үзэг",
                    Price = 500,
                    StockQuantity = 200,
                    CategoryId = 3,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Id = 3,
                    Name = "Тоног",
                    Price = 199000,
                    StockQuantity = 15,
                    CategoryId = 2,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}
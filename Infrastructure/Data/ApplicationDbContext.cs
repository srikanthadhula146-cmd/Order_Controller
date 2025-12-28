using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // FIXED Seed Data - Works with EF Core HasData()
            modelBuilder.Entity<Product>().HasData(
                new { Id = 1, Name = "Avengers: Endgame", Description = "Superhero movie", Price = 299.99m, ImageUrl = "/images/avengers.jpg" },
                new { Id = 2, Name = "Spider-Man", Description = "Superhero movie", Price = 249.99m, ImageUrl = "/images/spiderman.jpg" },
                new { Id = 3, Name = "Inception", Description = "Sci-fi movie", Price = 199.99m, ImageUrl = "/images/inception.jpg" }
            );


            base.OnModelCreating(modelBuilder);
        }

    }
}


using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using project.Models;

namespace project.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        // جداول سفارش‌ها
        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // تنظیم قیمت‌ها
            modelBuilder.Entity<Product>().Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>().Property(p => p.OldPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>().Property(p => p.CostPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>().Property(p => p.Length)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>().Property(p => p.Width)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Product>().Property(p => p.Height)
                .HasColumnType("decimal(18,2)");

            // تنظیم قیمت سفارش
            modelBuilder.Entity<Order>().Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>().Property(o => o.UnitPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<OrderItem>().Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)");
        }
    }
}

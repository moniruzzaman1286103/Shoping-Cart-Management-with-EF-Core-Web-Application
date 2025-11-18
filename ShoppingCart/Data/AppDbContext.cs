using Microsoft.EntityFrameworkCore;
using ShoppingCart.Models;

namespace ShoppingCart.Data
{
   public class AppDbContext : DbContext
   {
      public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

      public DbSet<User> Users => Set<User>();
      public DbSet<Product> Products => Set<Product>();
      public DbSet<CartItem> CartItems => Set<CartItem>();
      public DbSet<Order> Orders => Set<Order>();
      public DbSet<OrderItem> OrderItems => Set<OrderItem>();

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);

         modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
         modelBuilder.Entity<CartItem>().HasOne(ci => ci.Product).WithMany().HasForeignKey(ci => ci.ProductId);
         modelBuilder.Entity<CartItem>().HasOne(ci => ci.User).WithMany().HasForeignKey(ci => ci.UserId);
         modelBuilder.Entity<OrderItem>().HasOne(oi => oi.Product).WithMany(p => p.OrderItems).HasForeignKey(oi => oi.ProductId);
         modelBuilder.Entity<OrderItem>().HasOne(oi => oi.Order).WithMany(o => o.Items).HasForeignKey(oi => oi.OrderId);
         modelBuilder.Entity<Order>().HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId);

         modelBuilder.Entity<User>().HasData(
          new User { Id = 1, Username = "admin", Password = "admin123", Role = "Admin", IsActive = true },
          new User { Id = 2, Username = "john", Password = "123456", Role = "Customer", IsActive = true }
);

         modelBuilder.Entity<Product>().HasData(
             new Product { Id = 1, Name = "Keyboard", Description = "Mechanical keyboard", Price = 50, ImageUrl = "keyboard.jpg" },
             new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 30, ImageUrl = "mouse.jpg" },
             new Product { Id = 3, Name = "Monitor", Description = "24 inch monitor", Price = 150, ImageUrl = "monitor.jpg" }
         );
      }
   }
}

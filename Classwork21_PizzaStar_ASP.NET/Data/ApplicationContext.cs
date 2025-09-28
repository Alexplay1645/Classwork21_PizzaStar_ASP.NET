using Classwork21_PizzaStar_ASP.NET.Models;
using Classwork21_PizzaStar_ASP.NET.Models.Cart;
using Classwork21_PizzaStar_ASP.NET.Models.Checkout;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Classwork21_PizzaStar_ASP.NET.Data
{
    public class ApplicationContext : IdentityDbContext<User>
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderDetails> OrderDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ShopCartItem>()
                .Property(u => u.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Order>()
                .Property(u => u.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            base.OnModelCreating(modelBuilder);
        }


    }
}

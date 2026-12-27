using E_CommerceOrderManagement.Core.Auth;
using E_CommerceOrderManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceOrderManagement.Repository.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply all entity configurations from this assembly.
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(StoreContext).Assembly);
        }

        // Authentication
        public DbSet<AppUser> AppUsers { get; set; }

        // Main Entities
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Discount> Discounts { get; set; }
    }
}
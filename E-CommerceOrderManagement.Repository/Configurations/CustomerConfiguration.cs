using E_CommerceOrderManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceOrderManagement.Repository.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            // Table
            builder.ToTable("Customers");

            // Primary Key
            builder.HasKey(c => c.Id);

            // Properties
            builder.Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(c => c.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            // Relationships

            // One Customer has many Orders.
            // One Order belongs to one Customer.
            builder.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // One Customer can have one AppUser.
            // One AppUser can be linked to one Customer.
            // The relationship is optional because AppUserId is nullable.
            builder.HasOne(c => c.AppUser)
                .WithOne(u => u.Customer)
                .HasForeignKey<Customer>(c => c.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes

            // Customer email must be unique.
            builder.HasIndex(c => c.Email)
                .IsUnique();

            // Each AppUser can only be linked to one Customer.
            // Multiple Customers can have a null AppUserId.
            builder.HasIndex(c => c.AppUserId)
                .IsUnique();
        }
    }
}
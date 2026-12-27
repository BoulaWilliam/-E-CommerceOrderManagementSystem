using E_CommerceOrderManagement.Core.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceOrderManagement.Repository.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            // Table
            builder.ToTable("AppUsers");

            // Primary Key
            builder.HasKey(u => u.Id);

            // Properties
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(u => u.Role)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(u => u.IsActive)
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            // Relationships

            // One AppUser can be linked to one Customer.
            // The relationship is configured in CustomerConfiguration
            // using Customer.AppUserId as the foreign key.
            // Admin accounts can exist without a Customer record.

            // Indexes

            // Each AppUser must have a unique email address.
            builder.HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
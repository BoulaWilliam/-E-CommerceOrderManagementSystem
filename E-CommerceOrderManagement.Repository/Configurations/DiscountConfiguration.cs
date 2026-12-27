
using E_CommerceOrderManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_CommerceOrderManagement.Repository.Configurations
{
    public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
    {
        public void Configure(EntityTypeBuilder<Discount> builder)
        {
            // Primary Key
            builder.HasKey(d => d.Id);

            // Properties
            builder.Property(d => d.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(d => d.DiscountType)
                .IsRequired();

            builder.Property(d => d.DiscountValue)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(d => d.StartDate)
                .IsRequired();

            builder.Property(d => d.EndDate)
                .IsRequired();

            builder.Property(d => d.MaximumUsage)
                .IsRequired();

            builder.Property(d => d.UsageCount)
                .IsRequired();

            builder.Property(d => d.IsActive)
                .IsRequired();

            // Unique Constraint
            builder.HasIndex(d => d.Code)
                .IsUnique();

            // Discount - Order Relationship
            builder.HasMany(d => d.Orders)
                .WithOne(o => o.Discount)
                .HasForeignKey(o => o.DiscountId)
                .OnDelete(DeleteBehavior.SetNull);

            // Check Constraints
            builder.ToTable("Discounts", table =>
            {
                table.HasCheckConstraint(
                    "CK_Discounts_DiscountValue",
                    "[DiscountValue] > 0");

                table.HasCheckConstraint(
                    "CK_Discounts_MaximumUsage",
                    "[MaximumUsage] > 0");

                table.HasCheckConstraint(
                    "CK_Discounts_UsageCount",
                    "[UsageCount] >= 0 AND [UsageCount] <= [MaximumUsage]");

                table.HasCheckConstraint(
                    "CK_Discounts_DateRange",
                    "[EndDate] > [StartDate]");


                table.HasCheckConstraint("CK_Discounts_PercentageValue","[DiscountType] <> 0 OR [DiscountValue] <= 100");
            });
        }
    }
}

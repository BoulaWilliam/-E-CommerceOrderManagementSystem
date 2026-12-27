using System;
using System.Collections.Generic;
using System.Text;

namespace E_CommerceOrderManagement.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }

        public string SKU { get; private set; } = string.Empty;

        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }



        //Relationship
        //One Category has many Products.
        public int CategoryId { get; private set; }

        public Category Category { get; private set; } = null!;

        //One Product can exist in many OrderItems.
        public ICollection<OrderItem> OrderItems { get; private set; } = new List<OrderItem>();

        private Product(){}

        public Product(string name,string? description,string sku,
        decimal price,int stockQuantity ,int categoryId)
        {
            Name = name;
            Description = description;
            SKU = sku;
            Price = price;
            StockQuantity = stockQuantity;
            CategoryId = categoryId;

            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(
           string name,
           string? description,
           string sku,
           decimal price,
           int stockQuantity,
           int categoryId)
        {
            Name = name;
            Description = description;
            SKU = sku;
            Price = price;
            StockQuantity = stockQuantity;
            CategoryId = categoryId;

            UpdatedAt = DateTime.UtcNow;
        }
        // Method to check Active status of the product
        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        // Methods to manage stock quantity
        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            if (StockQuantity < quantity)
                throw new InvalidOperationException("Insufficient stock.");

            StockQuantity -= quantity;
        }

        public void RestoreStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            StockQuantity += quantity;
        }
    }
}

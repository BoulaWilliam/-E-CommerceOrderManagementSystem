
using E_CommerceOrderManagement.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace E_CommerceOrderManagement.Core.Entities
{
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatusEnum Status { get; private set; }
        public string ShippingAddress { get; private set; } = string.Empty;

        public int CustomerId { get; private set; }
        public Customer Customer { get; private set; } = null!;

        public ICollection<OrderItem> Items { get; private set; }
            = new HashSet<OrderItem>();

        public ICollection<Payment> Payments { get; private set; }
            = new HashSet<Payment>();

        public int? DiscountId { get; private set; }
        public Discount? Discount { get; private set; }

        private Order() { }

        public Order(int customerId, string shippingAddress)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (string.IsNullOrWhiteSpace(shippingAddress))
                throw new ArgumentException("Shipping address is required.");

            CustomerId = customerId;
            ShippingAddress = shippingAddress;
            OrderDate = DateTime.UtcNow;
            Status = OrderStatusEnum.Pending;
            TotalAmount = 0;
        }

        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            Items.Add(item);
            CalculateTotalAmount();
        }

        public void CalculateTotalAmount()
        {
            TotalAmount = Items.Sum(item => item.Subtotal);
        }

        public void UpdateShippingAddress(string shippingAddress)
        {
            if (string.IsNullOrWhiteSpace(shippingAddress))
                throw new ArgumentException("Shipping address is required.");

            ShippingAddress = shippingAddress;
        }

        public void UpdateTotalAmount(decimal totalAmount)
        {
            if (totalAmount < 0)
                throw new ArgumentException("Total amount cannot be negative.");

            TotalAmount = totalAmount;
        }

        public void ApplyDiscount(Discount discount, decimal discountAmount)
        {
            if (discount == null)
                throw new ArgumentNullException(nameof(discount));

            if (DiscountId.HasValue)
                throw new InvalidOperationException(
                    "A discount has already been applied to this order.");

            if (discountAmount < 0 || discountAmount > TotalAmount)
                throw new ArgumentException("Invalid discount amount.");

            Discount = discount;
            DiscountId = discount.Id;

            TotalAmount -= discountAmount;
        }

        public void UpdateStatus(OrderStatusEnum status)
        {
            bool isValidTransition = Status switch
            {
                OrderStatusEnum.Pending =>
                    status == OrderStatusEnum.Confirmed ||
                    status == OrderStatusEnum.Cancelled,

                OrderStatusEnum.Confirmed =>
                    status == OrderStatusEnum.Shipped ||
                    status == OrderStatusEnum.Cancelled,

                OrderStatusEnum.Shipped =>
                    status == OrderStatusEnum.Delivered,

                _ => false
            };

            if (!isValidTransition)
                throw new InvalidOperationException(
                    $"Cannot change order status from {Status} to {status}.");

            Status = status;
        }
    }
}

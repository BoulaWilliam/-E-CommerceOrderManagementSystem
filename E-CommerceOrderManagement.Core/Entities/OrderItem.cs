
namespace E_CommerceOrderManagement.Core.Entities
{
    public class OrderItem : BaseEntity
    {
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal Subtotal { get; private set; }

        // Relationship: One Order has many OrderItems
        public int OrderId { get; private set; }
        public Order Order { get; private set; } = null!;

        // Relationship: One Product has many OrderItems
        public int ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        private OrderItem() { }

        public OrderItem(int productId, int quantity, decimal unitPrice)
        {
            if (productId <= 0)
                throw new ArgumentException("Product ID must be greater than zero.");

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            if (unitPrice <= 0)
                throw new ArgumentException("Unit price must be greater than zero.");

            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            Subtotal = quantity * unitPrice;
        }

        public void UpdateQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            Quantity = quantity;
            Subtotal = quantity * UnitPrice;
        }

        public void UpdateUnitPrice(decimal unitPrice)
        {
            if (unitPrice <= 0)
                throw new ArgumentException("Unit price must be greater than zero.");

            UnitPrice = unitPrice;
            Subtotal = Quantity * unitPrice;
        }
    }
}

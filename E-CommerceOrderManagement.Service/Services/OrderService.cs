
using AutoMapper;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Core.Enums;
using E_CommerceOrderManagement.Core.Specifications.OrderSpecification;
using E_CommerceOrderManagement.Core.Specifications.PaymentSpecification;
using E_CommerceOrderManagement.Service.DTOs.Order;
using E_CommerceOrderManagement.Service.Interfaces;


namespace E_CommerceOrderManagement.Service.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Get All Orders (Admin)
        public async Task<IReadOnlyList<OrderResponseDto>> GetAllAsync()
        {
            var spec = new OrdersWithDetailsSpecification();

            var orders = await _unitOfWork.Orders.GetAllWithSpecAsync(spec);

            return _mapper.Map<IReadOnlyList<OrderResponseDto>>(orders);
        }

        // Get Order By ID
        public async Task<OrderResponseDto?> GetByIdAsync(int id)
        {
            var spec = new OrderByIdWithDetailsSpecification(id);

            var order = await _unitOfWork.Orders.GetByIdWithSpecAsync(spec);

            if (order == null)
                return null;

            return _mapper.Map<OrderResponseDto>(order);
        }

        // Get Customer Orders
        public async Task<IReadOnlyList<OrderResponseDto>> GetCustomerOrdersAsync(int customerId)
        {
            var spec = new CustomerOrdersSpecification(customerId);

            var orders = await _unitOfWork.Orders.GetAllWithSpecAsync(spec);

            return _mapper.Map<IReadOnlyList<OrderResponseDto>>(orders);
        }

        // Filter Orders By Status
        public async Task<IReadOnlyList<OrderResponseDto>> GetByStatusAsync(
            OrderStatusEnum status)
        {
            var spec = new OrdersByStatusSpecification(status);

            var orders = await _unitOfWork.Orders.GetAllWithSpecAsync(spec);

            return _mapper.Map<IReadOnlyList<OrderResponseDto>>(orders);
        }

        // Create Order
        public async Task<OrderResponseDto> CreateAsync(CreateOrderDto dto)
        {
            // 1. Validate order items
            if (dto.Items == null || !dto.Items.Any())
                throw new InvalidOperationException("Order must contain at least one item.");

            if (dto.Items.GroupBy(i => i.ProductId).Any(g => g.Count() > 1))
                throw new InvalidOperationException("Duplicate products are not allowed.");

            // 2. Check customer
            var customer = await _unitOfWork.Customers.GetByIdAsync(dto.CustomerId);

            if (customer == null)
                throw new KeyNotFoundException("Customer not found.");

            // 3. Create order
            var order = new Order(dto.CustomerId, dto.ShippingAddress);

            // 4. Validate products and add order items
            foreach (var item in dto.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);

                if (product == null)
                    throw new KeyNotFoundException(
                        $"Product with ID {item.ProductId} not found.");

                if (!product.IsActive)
                    throw new InvalidOperationException(
                        $"Product {product.Name} is not active.");

                if (product.StockQuantity < item.Quantity)
                    throw new InvalidOperationException(
                        $"Insufficient stock for product {product.Name}.");

                var orderItem = new OrderItem(
                    product.Id,
                    item.Quantity,
                    product.Price
                );

                order.AddItem(orderItem);

                product.ReduceStock(item.Quantity);

                _unitOfWork.Products.Update(product);
            }

            // 5. Apply discount if provided
            if (!string.IsNullOrWhiteSpace(dto.DiscountCode))
            {
                var discounts = await _unitOfWork.Discounts.GetAllAsync();

                var discount = discounts.FirstOrDefault(d =>
                    d.Code.Equals(
                        dto.DiscountCode.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (discount == null)
                    throw new KeyNotFoundException("Discount code not found.");

                if (!discount.IsValid())
                    throw new InvalidOperationException(
                        "Discount is inactive, expired, or has reached its usage limit.");

                var discountAmount = discount.CalculateDiscount(order.TotalAmount);

                order.ApplyDiscount(discount, discountAmount);

                discount.IncrementUsageCount();

                _unitOfWork.Discounts.Update(discount);
            }

            // 6. Save order and changes
            await _unitOfWork.Orders.AddAsync(order);

            await _unitOfWork.CompleteAsync();

            // 7. Reload order with details
            var savedOrder = await _unitOfWork.Orders.GetByIdWithSpecAsync(
                new OrderByIdWithDetailsSpecification(order.Id));

            return _mapper.Map<OrderResponseDto>(savedOrder);
        }
        // Cancel Order
        public async Task<bool> CancelAsync(int id)
        {
            var spec = new OrderByIdWithDetailsSpecification(id);

            var order = await _unitOfWork.Orders.GetByIdWithSpecAsync(spec);

            if (order == null)
                throw new KeyNotFoundException("Order was not found.");

            order.UpdateStatus(OrderStatusEnum.Cancelled);

            foreach (var item in order.Items)
            {
                item.Product.RestoreStock(item.Quantity);
            }

            await _unitOfWork.CompleteAsync();

            return true;
        }


        public async Task<bool> UpdateStatusAsync(
            int id,
            OrderStatusEnum status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            // Validate payment before confirming the order
            if (status == OrderStatusEnum.Confirmed)
            {
                var payments = await _unitOfWork.Payments.GetAllWithSpecAsync(
                    new OrderPaymentsSpecification(id));

                var successfulPayments = payments
                    .Where(p => p.PaymentStatus == PaymentStatusEnum.Successful)
                    .Sum(p => p.Amount);

                if (successfulPayments < order.TotalAmount)
                    throw new InvalidOperationException(
                        "Cannot confirm order. The order has not been fully paid.");
            }

            // Update Order Status
            order.UpdateStatus(status);

            await _unitOfWork.CompleteAsync();

            return true;
        }

    }
}

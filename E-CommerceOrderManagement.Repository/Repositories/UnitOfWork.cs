using E_CommerceOrderManagement.Core.Auth;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Repository.Data;
using E_CommerceOrderManagement.Repository.Interfaces;

namespace E_CommerceOrderManagement.Repository.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _context;

        public IGenericRepository<AppUser> AppUsers { get; }

        public IGenericRepository<Category> Categories { get; }

        public IGenericRepository<Product> Products { get; }

        public IGenericRepository<Customer> Customers { get; }

        public IGenericRepository<Order> Orders { get; }

        public IGenericRepository<OrderItem> OrderItems { get; }

        public IGenericRepository<Payment> Payments { get; }

        public IGenericRepository<Discount> Discounts { get; }

        public UnitOfWork(StoreContext context)
        {
            _context = context;

            AppUsers = new GenericRepository<AppUser>(_context);

            Categories = new GenericRepository<Category>(_context);
            Products = new GenericRepository<Product>(_context);
            Customers = new GenericRepository<Customer>(_context);
            Orders = new GenericRepository<Order>(_context);
            OrderItems = new GenericRepository<OrderItem>(_context);
            Payments = new GenericRepository<Payment>(_context);
            Discounts = new GenericRepository<Discount>(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
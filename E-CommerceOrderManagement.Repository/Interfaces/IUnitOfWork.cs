using E_CommerceOrderManagement.Core.Auth;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Repository.Interfaces;

public interface IUnitOfWork
{
    //Auth
    IGenericRepository<AppUser> AppUsers { get; }
    //Entities
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Customer> Customers { get; }
    IGenericRepository<Order> Orders { get; }
    IGenericRepository<OrderItem> OrderItems { get; }
    IGenericRepository<Payment> Payments { get; }
    IGenericRepository<Discount> Discounts { get; }

    Task<int> CompleteAsync();
}
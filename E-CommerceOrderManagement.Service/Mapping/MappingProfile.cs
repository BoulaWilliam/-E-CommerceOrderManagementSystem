
using AutoMapper;
using E_CommerceOrderManagement.Core.Entities;
using E_CommerceOrderManagement.Service.DTOs.Category;
using E_CommerceOrderManagement.Service.DTOs.Product;
using E_CommerceOrderManagement.Service.DTOs.Customer;
using E_CommerceOrderManagement.Service.DTOs.Order;
using E_CommerceOrderManagement.Service.DTOs.Payment;
using E_CommerceOrderManagement.Service.DTOs.Discount;

namespace E_CommerceOrderManagement.Service.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Category Mappings

            CreateMap<CreateCategoryDto, Category>()
                .ConstructUsing(dto => new Category(
                    dto.Name,
                    dto.Description
                ));

            CreateMap<Category, CategoryResponseDto>();

            #endregion


            #region Product Mappings

            CreateMap<CreateProductDto, Product>()
                .ConstructUsing(dto => new Product(
                    dto.Name,
                    dto.Description,
                    dto.SKU,
                    dto.Price,
                    dto.StockQuantity,
                    dto.CategoryId
                ));

            CreateMap<Product, ProductResponseDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.Name));

            #endregion


            #region Customer Mappings

            CreateMap<CreateCustomerDto, Customer>()
                .ConstructUsing(dto => new Customer(
                    dto.FullName,
                    dto.Email,
                    dto.PhoneNumber
                ));

            CreateMap<Customer, CustomerResponseDto>();

            #endregion


            #region Order Mappings

            CreateMap<Order, OrderResponseDto>()
                .ForMember(dest => dest.DiscountId,
                    opt => opt.MapFrom(src => src.DiscountId))
                .ForMember(dest => dest.DiscountCode,
                    opt => opt.MapFrom(src =>
                        src.Discount != null ? src.Discount.Code : null))
                .ForMember(dest => dest.DiscountValue,
                    opt => opt.MapFrom(src =>
                        src.Discount != null
                            ? src.Discount.DiscountValue
                            : (decimal?)null))
                .ForMember(dest => dest.DiscountAmount,
                    opt => opt.MapFrom(src =>
                        src.Items.Sum(item => item.Subtotal) - src.TotalAmount));

            #endregion


            #region OrderItem Mappings

            CreateMap<OrderItem, OrderItemResponseDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name));

            #endregion


            #region Payment Mappings

            CreateMap<CreatePaymentDto, Payment>()
                .ConstructUsing(dto => new Payment(
                    dto.OrderId,
                    dto.Amount,
                    dto.PaymentMethod
                ));

            CreateMap<Payment, PaymentResponseDto>();

            #endregion


            #region Discount Mappings

            CreateMap<CreateDiscountDto, Discount>()
                .ConstructUsing(dto => new Discount(
                    dto.Code,
                    dto.DiscountType,
                    dto.DiscountValue,
                    dto.StartDate,
                    dto.EndDate,
                    dto.MaximumUsage
                ));

            CreateMap<Discount, DiscountResponseDto>();

            #endregion
        }
    }
}

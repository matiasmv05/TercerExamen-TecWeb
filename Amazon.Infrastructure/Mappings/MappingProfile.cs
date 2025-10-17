using Amazon.Core.Entities;
using Amazon.infrastructure.DTOs;
using Amazon.Infrastructure.DTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amazon.Infrastructure.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User Mappings
            CreateMap<User, UserDto>();
            CreateMap<UserDto, User>()
                .ForMember(dest => dest.Billetera, opt => opt.MapFrom(src => 0m))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Product Mappings
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Order Mappings 
            CreateMap<Order, OrderDto>()
             .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId)) 
             .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems));

            CreateMap<OrderDto, Order>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId)) 
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Payment, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // OrderItem Mappings 
            CreateMap<Order_Item, OrderItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => src.Quantity * src.UnitPrice));

            CreateMap<OrderItemDto, Order_Item>()
                .ForMember(dest => dest.Product, opt => opt.Ignore()) // Ignorar para evitar referencias circulares
                .ForMember(dest => dest.Order, opt => opt.Ignore());

            // Payment Mappings
            CreateMap<Payment, PaymentDto>();
            CreateMap<PaymentDto, Payment>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}

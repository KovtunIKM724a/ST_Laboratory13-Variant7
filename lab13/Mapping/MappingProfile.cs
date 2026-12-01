using AutoMapper;
using lab13.Models;
using lab13.DTOs;

namespace lab13.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Payment, PaymentDto>();

            CreateMap<PaymentDto, Payment>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.OrderId,
                    opt => opt.Ignore());

            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.PaymentDto,
                    opt => opt.MapFrom(src => src.Payment));

            CreateMap<OrderDto, Order>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.PaymentId,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Payment,
                    opt => opt.MapFrom(src => src.PaymentDto));
        }
    }
}
using AutoMapper;
using DomainLayer.Models.BasketModels;
using Shared.DTOs.BasketDtos;

namespace ServiceLayer.MappingProfiles;

public class BasketMappingProfile : Profile
{
    public BasketMappingProfile()
    {
        CreateMap<CustomerBasket, BasketDto>().ReverseMap();
        CreateMap<BasketItem, BasketItemDto>().ReverseMap();
    }
}
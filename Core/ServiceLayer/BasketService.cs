using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.BasketModels;
using ServiceAbstractionLayer;
using Shared.DTOs.BasketDtos;

namespace ServiceLayer;

public class BasketService (IBasketRepository _repository, IMapper _mapper) : IBasketService
{
    public async Task<BasketDto> GetBasketAsync(string key)
    {
        var basket = await _repository.GetBasketAsync(key);
        if (basket == null) throw new BasketNotFound(key);
        return _mapper.Map<BasketDto>(basket);
    }

    public async Task<BasketDto> CreateOrUpdateBasketAsync(BasketDto basket)
    {
        var customerBasket = _mapper.Map<CustomerBasket>(basket);
        var createdOrUpdatedBasket = await _repository.CreateOrUpdateBasketAsync(customerBasket);
        if(createdOrUpdatedBasket is null) throw new Exception($"Can not update or create basket, please try again");
        return await GetBasketAsync(customerBasket.Id);
    }

    public async Task<bool> DeleteBasketAsync(string key) => await _repository.DeleteBasketAsync(key); 
}
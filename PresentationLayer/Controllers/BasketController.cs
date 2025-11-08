using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer;
using Shared.DTOs.BasketDtos;

namespace PresentationLayer;

[ApiController]
[Route("api/[controller]")]
public class BasketController (IServiceManager _serviceManager) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<BasketDto>> GetBasketAsync([FromQuery] string key)
    {
        var basket = await _serviceManager.BasketService.GetBasketAsync(key);
        return Ok(basket);
    }

    [HttpPost]
    public async Task<ActionResult<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket)
    {
        var customerBasket = await _serviceManager.BasketService.CreateOrUpdateBasketAsync(basket);
        return Ok(customerBasket);
    }
    
    [HttpDelete("{key}")]
    public async Task<ActionResult<bool>> DeleteBasket(string key)
    {
        var isDeleted = await _serviceManager.BasketService.DeleteBasketAsync(key);
        return Ok(isDeleted);
    }
}
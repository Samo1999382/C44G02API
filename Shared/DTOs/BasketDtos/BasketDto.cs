namespace Shared.DTOs.BasketDtos;

public class BasketDto
{
    public string Id { get; set; }
    public ICollection<BasketItemDto>  Items { get; set; }
}
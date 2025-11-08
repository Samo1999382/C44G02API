namespace DomainLayer.Exceptions;

public class BasketNotFound(string id) : NotFoundException($"Basket with this Id: {id} is not found")
{
    
}
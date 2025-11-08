namespace DomainLayer.Exceptions;

public sealed class ProductNotFound(int id) : NotFoundException($"Product with this Id: {id} is not found")
{
    
}
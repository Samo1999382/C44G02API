namespace ServiceAbstractionLayer;

public interface IServiceManager
{
    IProductService ProductService { get; }
    IBasketService BasketService { get; }
}
namespace Shared;

public class ProductQueryParams
{
    public int? BrandId { get; set; }
    public int? TypeId { get; set; }
    public ProductSortingOptions SortingOption { get; set; }
    public string? SearchString { get; set; }
    private const int DefaultPageSize = 5;
    private const int MaxPageSize = 10;
    public int PageIndex { get; set; } = 1;
    private int _pageSize;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > MaxPageSize) ? DefaultPageSize : value;
    }
}
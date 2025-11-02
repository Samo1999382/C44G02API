namespace Shared;

public class PagenatedResult<Dto>
{
    public PagenatedResult(int pageIndex, int pageSize, int totalCount, IEnumerable<Dto> items)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalCount = totalCount;
        Items = items;
    }

    public int PageIndex {get;}
    public int PageSize {get;}
    
    public int TotalCount {get;}
    
    public IEnumerable<Dto> Items {get;}
}
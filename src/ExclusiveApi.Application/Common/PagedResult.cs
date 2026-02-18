namespace ExclusiveApi.Application.Common;

public class PagedResult<T>
{
    public List<T> Items { get; private set; }
    public int TotalRecords { get; private set; }
    public int PageNumber { get; private set; }
    public int PageSize { get; private set; }

    public int TotalPages =>
        PageSize <= 0 ? 0 :
        (int)Math.Ceiling((double)TotalRecords / PageSize);

    public PagedResult(
        List<T> items,
        int totalRecords,
        int pageNumber,
        int pageSize)
    {
        Items = items;
        TotalRecords = totalRecords;
        PageNumber = pageNumber;
        PageSize = pageSize;
    }
}
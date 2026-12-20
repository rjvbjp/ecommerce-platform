namespace BuildingBlock.Contracts.Responses;
public sealed class PagedResponse<T>(IEnumerable<T> items, int total, int number, int size)
{
    public IEnumerable<T> Items { get; private set; } = items;
    public int TotalRecords { get; private set; } = total;
    public int PageNumber { get; private set; } = number;
    public int PageSize { get; private set; } = size;
    public int TotalPages =>
        (int)Math.Ceiling(TotalRecords / (double)PageSize);

    public static PagedResponse<T> Create(IEnumerable<T> items,int total,int number,int size) => new PagedResponse<T>(items, total, number, size);
    


}
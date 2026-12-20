
public record PagedAndSortedRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }      // field to sort on
    public bool IsDescending { get; set; }  // ASC / DESC
}

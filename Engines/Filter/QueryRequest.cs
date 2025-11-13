using System.ComponentModel.DataAnnotations;

namespace RealTimeCollaborativeApp.Engines.Filter;

public class QueryRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Page must greater than 0")]
    public int Page { get; set; } = 1;
    [Range(1, int.MaxValue, ErrorMessage = "Page must greater than 0")]
    public int Size { get; set; } = 10;
    public string? GlobalSearch { get; set; }
    public bool UseOrFilters { get; set; } = false;

    public List<FilterRule>? Filters { get; set; }
    public List<SortRule>? Sort { get; set; }
}

public class FilterRule
{
    public string Field { get; set; } = default!;
    public FilterOperator Op { get; set; } = FilterOperator.Eq; // eq, ne, gt, gte, lt, lte, like, in, nin, btw
    public object? Val { get; set; }
}

public class SortRule
{
    public string Field { get; set; } = default!;
    public SortDirection Dir { get; set; } = SortDirection.Asc; // asc | desc
}


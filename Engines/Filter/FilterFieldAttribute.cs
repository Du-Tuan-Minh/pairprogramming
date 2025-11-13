namespace RealTimeCollaborativeApp.Engines.Filter;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class FilterFieldAttribute : Attribute
{
    public string Field { get; }
    public string[] TargetProperties { get; }
    public FilterOperator[] SupportedOperators { get; }
    public bool IsGlobal { get; }
    public bool CanSort { get; }

    public FilterFieldAttribute(
        string? field,
        string[]? targetProperties = null,
        bool isGlobal = false,
        bool canSort = false,
        params FilterOperator[] supportedOperators
        )
    {
        Field = field!;
        TargetProperties = targetProperties ?? new[] { field! } ;
        IsGlobal = isGlobal;
        SupportedOperators = supportedOperators?.Length > 0
            ? supportedOperators
            : Enum.GetValues<FilterOperator>();
        CanSort = canSort;
    }
}


public class FilterRuleInfo
{
    public string Field { get; set; } = default!;
    public string[] TargetProperties { get; set; } = default!;
    public bool IsGlobal { get; set; }
    public FilterOperator[] SupportedOperators { get; set; } = Array.Empty<FilterOperator>();
    public bool CanSort { get; set; }
    public string DataType { get; set; } = "string";
    public string DisplayName { get; set; } = string.Empty;
    public string? Description { get; set; }
}


//[FilterField("name", new[] { "FirstName", "LastName" }, isGlobal: true)]
//[FilterField("email", new[] { "Email" }, isGlobal: true)]
//[FilterField("status", new[] { "Status" })]
//[FilterField("price", new[] { "Price" })]
//[FilterField("category", new[] { "CategoryId" })]
//[FilterField("created", new[] { "CreatedAt" })]
// //For custom operators
//[FilterField("price", new[] { "Price" }, supportedOperators: new[] { FilterOperator.Gt, FilterOperator.Lt, FilterOperator.Btw })]
//public class User
//{
//    public int Id { get; set; }
//    public string FirstName { get; set; } = "";
//    public string LastName { get; set; } = "";
//    public string Email { get; set; } = "";
//    public string Status { get; set; } = "";
//    public decimal Price { get; set; }
//    public int CategoryId { get; set; }
//    public DateTime CreatedAt { get; set; }


// With sort
//[FilterField("name", new[] { "FirstName", "LastName" }, isGlobal: true, canSort: true)]
//[FilterField("email", new[] { "Email" }, canSort: false)]
//[FilterField("created", new[] { "CreatedAt" }, canSort: true)]
//public class UserFilter : BaseFilterModel<User> { }


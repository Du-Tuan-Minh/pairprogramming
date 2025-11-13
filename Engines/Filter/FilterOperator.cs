

using System.ComponentModel;

namespace RealTimeCollaborativeApp.Engines.Filter;

public enum FilterOperator
{
    [Description("Equals")]
    Eq,     // =
    [Description("Not Equals")]
    Ne,     // !=
    [Description("Greater Than")]
    Gt,     // >
    [Description("Less Than")]
    Lt,     // <
    [Description("Greater Than or Equals")]
    Gte,    // >=
    [Description("Less Than or Equals")]
    Lte,    // <=
    [Description("Contains")]
    Like,   // contains
    [Description("In")]
    In,     // IN
    [Description("Not In")]
    Nin,    // NOT IN
    [Description("Between")]
    Btw     // BETWEEN
}

public enum SortDirection
{
    Asc,
    Desc
}

public static class FilterOperatorDefaults
{
    public static readonly FilterOperator[] StringOperators =
        { FilterOperator.Eq, FilterOperator.Ne, FilterOperator.Like, FilterOperator.In, FilterOperator.Nin };

    public static readonly FilterOperator[] NumberOperators =
        { FilterOperator.Eq, FilterOperator.Ne, FilterOperator.Gt, FilterOperator.Lt, FilterOperator.Gte, FilterOperator.Lte, FilterOperator.In, FilterOperator.Nin, FilterOperator.Btw };

    public static readonly FilterOperator[] DateOperators =
        { FilterOperator.Eq, FilterOperator.Ne, FilterOperator.Gt, FilterOperator.Lt, FilterOperator.Gte, FilterOperator.Lte, FilterOperator.Btw };

    public static readonly FilterOperator[] BooleanOperators =
        { FilterOperator.Eq, FilterOperator.Ne };

    public static readonly FilterOperator[] EnumOperators =
        { FilterOperator.Eq, FilterOperator.Ne, FilterOperator.In, FilterOperator.Nin };

    public static FilterOperator[] ForType(string dataType) => dataType switch
    {
        "string" => StringOperators,
        "number" => NumberOperators,
        "date" => DateOperators,
        "boolean" => BooleanOperators,
        "enum" => EnumOperators,
        _ => StringOperators
    };
}

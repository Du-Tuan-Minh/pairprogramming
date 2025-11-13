
using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

namespace RealTimeCollaborativeApp.Engines.Filter;

public static class DynamicQueryEngine
{
    // 🧠 Cache metadata
    private static readonly ConcurrentDictionary<Type, List<FilterFieldAttribute>> FilterAttrCache = new();
    private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> PropertyCache = new();
    private static ILogger? _logger;

    public static void SetLogger(ILogger? logger) => _logger = logger;
    public static IQueryable<T> ApplySmartQuery<T, TDto>(this IQueryable<T> query, QueryRequest? request)
        where T : class
        where TDto : class
    {
        if (request == null)
        {
            _logger?.LogInformation("No QueryRequest provided for {EntityType}", typeof(T).Name);
            return query;
        }

        var entityType = typeof(T);
        var dtoType = typeof(TDto);
        var param = Expression.Parameter(entityType, "x");

        var attrs = FilterAttrCache.GetOrAdd(dtoType, t =>
            t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .SelectMany(p => p.GetCustomAttributes<FilterFieldAttribute>(inherit: true)
                    .Select(attr => new { Property = p, Attribute = attr }))
                .Select(x => x.Attribute)
                .ToList());

        var props = PropertyCache.GetOrAdd(entityType,
            t => t.GetProperties(BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)
                  .ToDictionary(p => p.Name.ToLower(), p => p));

        var dtoProps = dtoType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(p => p.Name.ToLower(), p => p);

        Expression? combined = null;

        _logger?.LogInformation("Applying SmartQuery for {EntityType} with DTO {DtoType}", entityType.Name, dtoType.Name);

        // Global Search
        if (!string.IsNullOrWhiteSpace(request.GlobalSearch))
        {
            _logger?.LogInformation("Global search: '{Search}'", request.GlobalSearch);
            var globalExprs = attrs
                .Where(a => a.IsGlobal)
                .Select(a => BuildContains(param, a.TargetProperties, request.GlobalSearch!, props))
                .Where(e => e != null)
                .ToList();

            var autoGlobalExprs = dtoProps.Keys
                .Where(dtoField => !attrs.Any(a => a.Field.Equals(dtoField, StringComparison.OrdinalIgnoreCase)))
                .Select(dtoField => BuildContains(param, new[] { dtoField }, request.GlobalSearch!, props))
                .Where(e => e != null)
                .ToList();

            var globalCombined = Combine(globalExprs.Concat(autoGlobalExprs), useOr: true);
            combined = Combine([combined, globalCombined], useOr: false);
        }

        // Filters
        if (request.Filters?.Any() == true)
        {
            var filterExprs = new List<Expression>();

            foreach (var f in request.Filters)
            {
                if (string.IsNullOrWhiteSpace(f.Field)) continue;

                _logger?.LogInformation("Processing filter: {Field} {Op} {Val}", f.Field, f.Op, f.Val);

                var attr = attrs.FirstOrDefault(a => a.Field.Equals(f.Field, StringComparison.OrdinalIgnoreCase));
                var targetFieldNames = attr?.TargetProperties ?? new[] { f.Field };
                var (sampleProp, _, _) = GetPropertyInfoFromPath(entityType, targetFieldNames.First(), props);

                var effectiveOp = GetEffectiveOperator(
                    f.Op,
                    sampleProp?.PropertyType ?? typeof(string),
                    f.Val,
                    attr?.SupportedOperators
                );

                Expression? expr = BuildMultiFieldComparison(param, targetFieldNames, f.Val, effectiveOp, props);

                if (expr != null)
                    filterExprs.Add(expr);
            }

            var filterCombined = Combine(filterExprs, useOr: request.UseOrFilters);
            combined = Combine([combined, filterCombined], useOr: false);
        }

        // WHERE
        if (combined != null)
        {
            _logger?.LogInformation("Applying {EntityType} filters...", entityType.Name);
            var lambda = Expression.Lambda<Func<T, bool>>(combined, param);
            query = query.Where(lambda);
        }

        // SORT
        if (request.Sort?.Any() == true)
        {
            bool first = true;
            foreach (var s in request.Sort)
            {
                var attr = attrs.FirstOrDefault(a => a.Field.Equals(s.Field, StringComparison.OrdinalIgnoreCase));
                if (attr is { CanSort: false })
                {
                    _logger?.LogWarning("Sorting disabled for field {Field}", s.Field);
                    continue;
                }

                var targetField = attr?.TargetProperties.FirstOrDefault() ?? s.Field;
                var (prop, elementType, isCollection) = GetPropertyInfoFromPath(entityType, targetField, props);
                if (prop == null)
                {
                    _logger?.LogWarning("Skipping sort for field {Field}: Property not found", targetField);
                    continue;
                }

                _logger?.LogInformation("Sorting by {Field} {Dir}", s.Field, s.Dir);

                bool isCollectionPath;
                Type? collectionElementType;
                var propAccess = BuildPropertyAccessExpression(param, targetField, prop.PropertyType, out isCollectionPath, out collectionElementType);
                var nonNullableType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                Expression orderExpression;
                if (isCollectionPath && elementType != null)
                {
                    var elementParam = Expression.Parameter(elementType, "m");
                    var subProp = elementType.GetProperty(targetField.Split('.').Last(), BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                    if (subProp == null)
                    {
                        _logger?.LogWarning("Sub-property {SubProp} not found on type {Type}", targetField.Split('.').Last(), elementType.Name);
                        continue;
                    }

                    var subPropAccess = Expression.Property(elementParam, subProp);
                    var lambda = Expression.Lambda(subPropAccess, elementParam);
                    var innerMethodName = s.Dir == SortDirection.Desc ? nameof(Enumerable.Max) : nameof(Enumerable.Min);

                    // Null-safe collection check for sorting
                    orderExpression = Expression.Condition(
                        Expression.Equal(propAccess, Expression.Constant(null)),
                        Expression.Constant(GetDefaultValue(nonNullableType), nonNullableType),
                        Expression.Call(
                            typeof(Enumerable),
                            innerMethodName,
                            new[] { subProp.PropertyType },
                            propAccess,
                            lambda
                        )
                    );
                    nonNullableType = subProp.PropertyType;
                }
                else
                {
                    orderExpression = propAccess;
                    if (Nullable.GetUnderlyingType(prop.PropertyType) != null)
                    {
                        orderExpression = Expression.Condition(
                            Expression.Equal(propAccess, Expression.Constant(null)),
                            Expression.Constant(GetDefaultValue(nonNullableType), nonNullableType),
                            Expression.Property(propAccess, "Value")
                        );
                    }
                }

                var orderLambda = Expression.Lambda(orderExpression, param);

                var methodName = first
                    ? (s.Dir == SortDirection.Desc ? "OrderByDescending" : "OrderBy")
                    : (s.Dir == SortDirection.Desc ? "ThenByDescending" : "ThenBy");

                query = (IQueryable<T>)typeof(Queryable)
                    .GetMethods()
                    .Single(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(entityType, nonNullableType)
                    .Invoke(null, new object[] { query, orderLambda })!;

                first = false;
            }
        }

        _logger?.LogInformation("SmartQuery completed for {EntityType}", entityType.Name);
        return query;
    }

    // ---------------------- Helpers ----------------------

    private static object GetDefaultValue(Type type)
    {
        if (type == typeof(string)) return string.Empty;
        if (type.IsValueType) return Activator.CreateInstance(type)!;
        return null!;
    }

    private static (PropertyInfo? Property, Type? ElementType, bool IsCollection) GetPropertyInfoFromPath(Type entityType, string path, Dictionary<string, PropertyInfo> props)
    {
        var parts = path?.Split('.') ?? Array.Empty<string>();
        Type currentType = entityType;
        PropertyInfo? currentProp = null;
        Type? elementType = null;
        bool isCollection = false;

        for (int i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            if (!props.TryGetValue(part.ToLower(), out currentProp))
            {
                currentProp = currentType.GetProperty(part, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (currentProp == null)
                {
                    _logger?.LogWarning("Property {Part} not found on type {Type}", part, currentType.Name);
                    return (null, null, false);
                }
            }
            currentType = currentProp.PropertyType;

            if (i < parts.Length - 1 && typeof(IEnumerable).IsAssignableFrom(currentType) && currentType != typeof(string))
            {
                isCollection = true;
                elementType = currentType.GetGenericArguments().FirstOrDefault() ?? currentType.GetElementType();
                if (elementType == null)
                {
                    _logger?.LogWarning("Cannot determine element type for collection {Type}", currentType.Name);
                    return (null, null, false);
                }
                currentType = elementType;
            }

            props = PropertyCache.GetOrAdd(currentType, t =>
                t.GetProperties(BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)
                    .ToDictionary(p => p.Name.ToLower(), p => p));
        }

        return (currentProp, elementType, isCollection);
    }

    private static Expression BuildPropertyAccessExpression(ParameterExpression param, string path, Type finalType, out bool isCollection, out Type? elementType)
    {
        Expression current = param;
        var parts = path.Split('.');
        Type currentType = param.Type;
        isCollection = false;
        elementType = null;

        for (int i = 0; i < parts.Length; i++)
        {
            var part = parts[i];
            var prop = currentType.GetProperty(part, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (prop == null)
            {
                _logger?.LogError("Property {Part} not found on type {Type}", part, currentType.Name);
                throw new InvalidOperationException($"Property {part} not found on type {currentType.Name}");
            }

            if (i < parts.Length - 1 && typeof(IEnumerable).IsAssignableFrom(prop.PropertyType) && prop.PropertyType != typeof(string))
            {
                isCollection = true;
                elementType = prop.PropertyType.GetGenericArguments().FirstOrDefault() ?? prop.PropertyType.GetElementType();
                if (elementType == null)
                {
                    _logger?.LogError("Cannot determine element type for collection {Type}", prop.PropertyType.Name);
                    throw new InvalidOperationException($"Cannot determine element type for collection {prop.PropertyType.Name}");
                }
            }

            Expression? propAccess = null;
            if (!(isCollection && i == parts.Length - 1))
            {
                propAccess = Expression.Property(current, prop);
            }

            if (i < parts.Length - 1 && !isCollection)
            {
                current = Expression.Condition(
                    Expression.Equal(current, Expression.Constant(null)),
                    Expression.Constant(null, propAccess!.Type),
                    propAccess
                );
            }
            else if (!(isCollection && i == parts.Length - 1))
            {
                current = propAccess!;
            }
            // else: for collection last part, skip - current remains collection access

            currentType = isCollection && elementType != null ? elementType : prop.PropertyType;
        }

        return current;
    }

    private static Expression BuildMultiFieldComparison(
        ParameterExpression param,
        string[] fields,
        object? value,
        FilterOperator op,
        Dictionary<string, PropertyInfo> props)
    {
        Expression? combined = null;
        foreach (var f in fields)
        {
            var (prop, elementType, isCollection) = GetPropertyInfoFromPath(param.Type, f, props);
            if (prop == null || value == null)
            {
                _logger?.LogWarning("Skipping filter for field {Field}: Property not found or value is null", f);
                continue;
            }

            bool isCollectionPath;
            Type? collectionElementType;
            var left = BuildPropertyAccessExpression(param, f, prop.PropertyType, out isCollectionPath, out collectionElementType);

            Expression expr;
            if (isCollectionPath && elementType != null)
            {
                var elementParam = Expression.Parameter(elementType, "m");
                var subProp = elementType.GetProperty(f.Split('.').Last(), BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (subProp == null)
                {
                    _logger?.LogWarning("Sub-property {SubProp} not found on type {Type}", f.Split('.').Last(), elementType.Name);
                    continue;
                }

                var subPropAccess = Expression.Property(elementParam, subProp);
                var subExpr = BuildComparison(subPropAccess, value, op, subProp.PropertyType);

                var lambda = Expression.Lambda(subExpr, elementParam);
                // Null-safe collection check
                expr = Expression.Condition(
                    Expression.Equal(left, Expression.Constant(null)),
                    Expression.Constant(false),
                    Expression.Call(
                        typeof(Enumerable),
                        nameof(Enumerable.Any),
                        new[] { elementType },
                        left,
                        lambda
                    )
                );
            }
            else
            {
                expr = BuildComparison(left, value, op, prop.PropertyType);
            }

            combined = combined == null ? expr : Expression.OrElse(combined, expr);
        }
        return combined ?? Expression.Constant(true);
    }

    private static Expression BuildComparison(Expression left, object value, FilterOperator op, Type type)
    {
        // Handle In, Nin, and Btw operators first for lists to avoid type mismatch
        if (op is FilterOperator.In or FilterOperator.Nin)
        {
            return BuildInExpression(left, value, Nullable.GetUnderlyingType(type) ?? type, op == FilterOperator.Nin);
        }
        if (op == FilterOperator.Btw)
        {
            return BuildBetweenExpression(left, value, Nullable.GetUnderlyingType(type) ?? type);
        }

        var underlyingType = Nullable.GetUnderlyingType(type) ?? type;
        var convertedValue = ConvertValue(underlyingType, value);

        if (convertedValue == null && !(!type.IsValueType || Nullable.GetUnderlyingType(type) != null))
        {
            throw new ArgumentException($"Cannot compare null value with non-nullable type {type.Name}");
        }

        var constVal = Expression.Constant(convertedValue, underlyingType);

        Expression comparisonLeft = left;
        if (Nullable.GetUnderlyingType(type) != null)
        {
            comparisonLeft = Expression.Property(left, "Value");
        }

        Expression comparison = op switch
        {
            FilterOperator.Eq => Expression.Equal(comparisonLeft, constVal),
            FilterOperator.Ne => Expression.NotEqual(comparisonLeft, constVal),
            FilterOperator.Gt => Expression.GreaterThan(comparisonLeft, constVal),
            FilterOperator.Gte => Expression.GreaterThanOrEqual(comparisonLeft, constVal),
            FilterOperator.Lt => Expression.LessThan(comparisonLeft, constVal),
            FilterOperator.Lte => Expression.LessThanOrEqual(comparisonLeft, constVal),
            FilterOperator.Like => underlyingType == typeof(string)
                ? Expression.Call(comparisonLeft, typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!, constVal)
                : Expression.Constant(true),
            _ => Expression.Equal(comparisonLeft, constVal)
        };

        bool canBeNull = !type.IsValueType || Nullable.GetUnderlyingType(type) != null;
        if (canBeNull)
        {
            var nullConst = Expression.Constant(null, type);
            var nullCheck = Expression.Equal(left, nullConst);
            var ifNull = Expression.Constant(op == FilterOperator.Ne, typeof(bool));
            comparison = Expression.Condition(nullCheck, ifNull, comparison, typeof(bool));
        }

        return comparison;
    }

    private static Expression BuildInExpression(Expression left, object value, Type type, bool negate)
    {
        if (value is not IEnumerable<object> list)
            throw new ArgumentException("IN/NIN requires array");

        var vals = list.Select(v => Convert.ChangeType(v, type)).ToList();
        var inConst = Expression.Constant(vals);
        var containsCall = Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), new[] { type }, inConst, left);
        return negate ? Expression.Not(containsCall) : containsCall;
    }

    private static Expression BuildBetweenExpression(Expression left, object value, Type type)
    {
        if (value is not IEnumerable<object> range || range.Count() != 2)
            throw new ArgumentException("BETWEEN requires exactly 2 values");

        var vals = range.Select(v => Convert.ChangeType(v, type)).ToArray();
        var min = Expression.Constant(vals[0]);
        var max = Expression.Constant(vals[1]);
        return Expression.AndAlso(
            Expression.GreaterThanOrEqual(left, min),
            Expression.LessThanOrEqual(left, max)
        );
    }

    private static Expression? BuildContains(ParameterExpression param, string[] fieldNames, string value, Dictionary<string, PropertyInfo> props)
    {
        var (prop, elementType, isCollection) = GetPropertyInfoFromPath(param.Type, fieldNames.First(), props);
        if (prop == null)
        {
            _logger?.LogWarning("Property {Field} not found for global search", fieldNames.First());
            return null;
        }

        bool isCollectionPath;
        Type? collectionElementType;
        var propAccess = BuildPropertyAccessExpression(param, fieldNames.First(), prop.PropertyType, out isCollectionPath, out collectionElementType);

        if (isCollectionPath && elementType != null)
        {
            var elementParam = Expression.Parameter(elementType, "m");
            var subProp = elementType.GetProperty(fieldNames.Last(), BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (subProp == null)
            {
                _logger?.LogWarning("Sub-property {SubProp} not found on type {Type}", fieldNames.Last(), elementType.Name);
                return null;
            }

            var subPropAccess = Expression.Property(elementParam, subProp);
            Expression containsExpr;

            if (subProp.PropertyType == typeof(string))
            {
                var toLower = Expression.Call(subPropAccess, nameof(string.ToLower), Type.EmptyTypes);
                containsExpr = Expression.Call(
                    toLower,
                    nameof(string.Contains),
                    Type.EmptyTypes,
                    Expression.Constant(value.ToLower())
                );
                containsExpr = Expression.Condition(
                    Expression.Equal(subPropAccess, Expression.Constant(null)),
                    Expression.Constant(false),
                    containsExpr
                );
            }
            else
            {
                var stringValue = Expression.Call(subPropAccess, nameof(object.ToString), Type.EmptyTypes);
                var toLower = Expression.Call(stringValue, nameof(string.ToLower), Type.EmptyTypes);
                containsExpr = Expression.Call(
                    toLower,
                    nameof(string.Contains),
                    Type.EmptyTypes,
                    Expression.Constant(value.ToLower())
                );
                containsExpr = Expression.Condition(
                    Expression.Equal(stringValue, Expression.Constant(null)),
                    Expression.Constant(false),
                    containsExpr
                );
            }

            var lambda = Expression.Lambda(containsExpr, elementParam);
            return Expression.Condition(
                Expression.Equal(propAccess, Expression.Constant(null)),
                Expression.Constant(false),
                Expression.Call(
                    typeof(Enumerable),
                    nameof(Enumerable.Any),
                    new[] { elementType },
                    propAccess,
                    lambda
                )
            );
        }
        else
        {
            if (prop.PropertyType == typeof(string))
            {
                var toLower = Expression.Call(propAccess, nameof(string.ToLower), Type.EmptyTypes);
                var containsExpr = Expression.Call(
                    toLower,
                    nameof(string.Contains),
                    Type.EmptyTypes,
                    Expression.Constant(value.ToLower())
                );
                return Expression.Condition(
                    Expression.Equal(propAccess, Expression.Constant(null)),
                    Expression.Constant(false),
                    containsExpr
                );
            }
            else
            {
                var stringValue = Expression.Call(propAccess, nameof(object.ToString), Type.EmptyTypes);
                var toLower = Expression.Call(stringValue, nameof(string.ToLower), Type.EmptyTypes);
                var containsExpr = Expression.Call(
                    toLower,
                    nameof(string.Contains),
                    Type.EmptyTypes,
                    Expression.Constant(value.ToLower())
                );
                return Expression.Condition(
                    Expression.Equal(propAccess, Expression.Constant(null)),
                    Expression.Constant(false),
                    containsExpr
                );
            }
        }
    }

    private static Expression? Combine(IEnumerable<Expression?> exprs, bool useOr)
    {
        Expression? combined = null;
        foreach (var e in exprs.Where(x => x != null))
            combined = combined == null ? e : (useOr ? Expression.OrElse(combined, e) : Expression.AndAlso(combined, e));
        return combined;
    }

    private static object? ConvertValue(Type type, object rawValue)
    {
        if (rawValue is IEnumerable<object> list) return list;
        var str = rawValue.ToString()!;
        if (type == typeof(string)) return str;
        if (type == typeof(Guid)) return Guid.Parse(str);
        if (type == typeof(DateTime)) return DateTime.Parse(str, CultureInfo.InvariantCulture);
        if (type.IsEnum) return Enum.Parse(type, str, true);
        if (Nullable.GetUnderlyingType(type) is Type underlying)
            return Convert.ChangeType(str, underlying, CultureInfo.InvariantCulture);
        return Convert.ChangeType(str, type, CultureInfo.InvariantCulture);
    }

    private static FilterOperator GetEffectiveOperator(
        FilterOperator op,
        Type propertyType,
        object? val,
        FilterOperator[]? allowedOps)
    {
        // Nếu filter không hợp lệ → fallback thông minh
        if (!Enum.IsDefined(typeof(FilterOperator), op))
            op = FilterOperator.Eq;

        // Nếu FE gửi mảng mà không phải IN → ép về IN
        bool isEnumerable = val is IEnumerable<object> && op is not (FilterOperator.In or FilterOperator.Nin or FilterOperator.Btw);
        if (isEnumerable)
            op = FilterOperator.In;

        // Kiểm tra kiểu dữ liệu
        Type nonNullable = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        // String: fallback LIKE
        if (nonNullable == typeof(string))
        {
            if (op == FilterOperator.Eq) op = FilterOperator.Like;
            return ValidateOperator(op, allowedOps, FilterOperatorDefaults.StringOperators);
        }

        // Enum: chỉ nên dùng eq/ne/in/nin
        if (nonNullable.IsEnum)
            return ValidateOperator(op, allowedOps, FilterOperatorDefaults.EnumOperators);

        // Date: between / gt / lt / gte / lte / eq
        if (nonNullable == typeof(DateTime))
        {
            if (val is IEnumerable<object> v && v.Count() == 2)
                op = FilterOperator.Btw;
            return ValidateOperator(op, allowedOps, FilterOperatorDefaults.DateOperators);
        }

        // Number: cho phép toàn bộ
        if (IsNumericType(nonNullable))
            return ValidateOperator(op, allowedOps, FilterOperatorDefaults.NumberOperators);

        return op;
    }

    private static FilterOperator ValidateOperator(FilterOperator op, FilterOperator[]? allowedOps, FilterOperator[] fallback)
    {
        var allowed = allowedOps?.Length > 0 ? allowedOps : fallback;
        return allowed.Contains(op) ? op : allowed.First();
    }

    private static bool IsNumericType(Type type)
    {
        var nonNullable = Nullable.GetUnderlyingType(type) ?? type;
        return nonNullable == typeof(int)
            || nonNullable == typeof(long)
            || nonNullable == typeof(double)
            || nonNullable == typeof(decimal)
            || nonNullable == typeof(float)
            || nonNullable == typeof(short)
            || nonNullable == typeof(byte);
    }
}




// Example usage in a service or controller:
//public abstract class BaseService<TEntity, TDto, TFilter>
//    where TEntity : class
//    where TFilter : BaseFilterModel
//{
//    protected readonly IUnitOfWork _uow;
//    protected readonly IMapper _mapper;

//    protected BaseService(IUnitOfWork uow, IMapper mapper)
//    {
//        _uow = uow;
//        _mapper = mapper;
//    }

//    public virtual async Task<PagedResult<TDto>> GetListAsync(QueryRequest request)
//    {
//        var query = _uow.GetRepository<TEntity>().GetAllAsQueryable();
//        var filtered = query.ApplySmartQuery<TEntity, TFilter>(request);

//        var total = await filtered.CountAsync();
//
//        var items = await filtered.ToPagedResultAsync(request.Page, request.Size);

//        return _mapper.Map<PagedResult<TDto>>(items);
//    }
//}

// Example in controller:
//[HttpPost("list")]
//    public async Task<IActionResult> GetUsers([FromBody] QueryRequest request)
//    {
//        var result = await _userService.GetListAsync(request);
//        return Ok(result);
//    } 
//}

// Request from frontend
//{
//  "page": 1,
//  "size": 10,
//  "globalSearch": "john",
//  "useOrFilters": false,
//  "filters": [
//    { "field": "price", "op": "gt", "val": 100 },
//    { "field": "category", "op": "in", "val": [1, 2, 3] }
//  ],
//  "sort": [
//    { "field": "created", "dir": "desc" },
//    { "field": "price", "dir": "asc" }
//  ]
//}
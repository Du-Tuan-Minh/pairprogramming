using System.Collections.Concurrent;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace RealTimeCollaborativeApp.Engines.Filter
{
    public static class FilterMetadataCache
    {
        private static readonly ConcurrentDictionary<Type, List<FilterRuleInfo>> _cache = new();
        private static ILogger? _logger;
        public static void SetLogger(ILogger? logger) => _logger = logger;


        public static List<FilterRuleInfo> GetFilterRules<T>() => GetFilterRules(typeof(T));

        public static List<FilterRuleInfo> GetFilterRules(Type filterType)
        {
            if (_cache.TryGetValue(filterType, out var rules))
                return rules;

            var newRules = BuildRules(filterType);
            _cache.TryAdd(filterType, newRules);
            return newRules;
        }

        private static List<FilterRuleInfo> BuildRules(Type filterType)
        {
            var entityType = GuessEntityType(filterType);
            var attrs = filterType.GetCustomAttributes<FilterFieldAttribute>(inherit: true);

            return attrs.Select(a =>
            {
                var targetProp = a.TargetProperties.FirstOrDefault();
                var (dataType, displayName, description) = InferDataTypeAndDisplay(entityType, targetProp);

                var ops = a.SupportedOperators?.Length > 0
                    ? a.SupportedOperators
                    : FilterOperatorDefaults.ForType(dataType);

                return new FilterRuleInfo
                {
                    Field = a.Field,
                    TargetProperties = a.TargetProperties,
                    IsGlobal = a.IsGlobal,
                    SupportedOperators = ops,
                    DataType = dataType,
                    CanSort = a.CanSort,
                    DisplayName = displayName ?? a.Field,
                    Description = description
                };
            }).ToList();
        }

        private static (string Type, string? DisplayName, string? Description) InferDataTypeAndDisplay(Type? entityType, string? propName)
        {
            if (entityType == null || string.IsNullOrWhiteSpace(propName))
                return ("string", null, null);

            var prop = entityType.GetProperty(propName,
                BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

            if (prop == null) return ("string", null, null);

            var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            var displayName = prop.GetCustomAttribute<DisplayAttribute>()?.Name;
            var description = prop.GetCustomAttribute<DescriptionAttribute>()?.Description;

            if (type == typeof(string)) return ("string", displayName, description);
            if (type == typeof(int) || type == typeof(long) || type == typeof(double) || type == typeof(decimal)) return ("number", displayName, description);
            if (type == typeof(DateTime)) return ("date", displayName, description);
            if (type == typeof(bool)) return ("boolean", displayName, description);
            if (type.IsEnum) return ("enum", displayName, description);

            return ("string", displayName, description);
        }

        private static Type? GuessEntityType(Type filterType)
        {
            var baseType = filterType.BaseType;
            if (baseType == null) return null;
            if (baseType.IsGenericType)
            {
                var args = baseType.GetGenericArguments();
                if (args.Length == 1)
                    return args[0];
            }
            return null;
        }

        private static (string InputType, bool Sortable) GetInputTypeAndSort(string dataType)
        {
            return dataType switch
            {
                "string" => ("text", true),
                "number" => ("number", true),
                "date" => ("date-range", true),
                "boolean" => ("checkbox", false),
                "enum" => ("select", true),
                _ => ("text", false)
            };
        }

        public static object ExportSchema<T>()
        {
            var rules = GetFilterRules(typeof(T));

            var dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in rules)
            {
                var (inputType, defaultSortable) = GetInputTypeAndSort(r.DataType);
                bool sortable = r.CanSort && defaultSortable;

                dict[r.Field] = new
                {
                    displayName = r.DisplayName,
                    description = r.Description,
                    type = r.DataType,
                    inputType,
                    operators = r.SupportedOperators.Select(o => o.ToString().ToLowerInvariant()).ToArray(),
                    sortable,
                    properties = r.TargetProperties,
                    isGlobal = r.IsGlobal
                };
            }

            return dict;
        }

        // ⚡️ Warmup toàn bộ filter model
        public static void Warmup(params Type[] filterTypes)
        {
            Console.WriteLine($"Starting FilterMetadata warmup for {filterTypes.Length} filters");

            foreach (var t in filterTypes)
            {
                try
                {
                    GetFilterRules(t);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to warmup FilterMetadata{ex.Message} for {t.Name}");
                }
            }

            Console.WriteLine("✅ FilterMetadata warmup completed");
        }

        internal static void SetLogger(ILogger<object> logger)
        {
            _logger = logger;
        }
    }


}

namespace RealTimeCollaborativeApp.Dtos;

using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class RangeDtoValidationAttribute : ValidationAttribute
{
    public object? MinValue { get; set; }
    public object? MaxValue { get; set; }

    public RangeDtoValidationAttribute(object? minValue = null, object? maxValue = null)
    {
        MinValue = minValue;
        MaxValue = maxValue;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        var type = value.GetType();
        var fromProp = type.GetProperty("From");
        var toProp = type.GetProperty("To");

        if (fromProp == null || toProp == null)
            return ValidationResult.Success;

        var fromValue = fromProp.GetValue(value);
        var toValue = toProp.GetValue(value);

        // ✅ Allow open-ended ranges
        if (fromValue == null && toValue == null)
            return ValidationResult.Success;

        // ✅ Ensure From <= To
        if (fromValue is IComparable fromComparable && toValue is IComparable toComparable)
        {
            if (fromValue != null && toValue != null && fromComparable.CompareTo(toValue) > 0)
                return new ValidationResult($"{validationContext.MemberName}: 'From' must be less than or equal to 'To'.");
        }

        // ✅ Type-safe min/max validation
        Type? valueType = fromValue?.GetType() ?? toValue?.GetType();

        if (valueType != null)
        {
            try
            {
                if (MinValue != null)
                {
                    object min = ConvertToType(MinValue, valueType);
                    if (fromValue is IComparable c1 && fromValue != null && c1.CompareTo(min) < 0)
                        return new ValidationResult($"{validationContext.MemberName}: 'From' value must be greater than or equal to {MinValue}.");
                    if (toValue is IComparable c2 && toValue != null && c2.CompareTo(min) < 0)
                        return new ValidationResult($"{validationContext.MemberName}: 'To' value must be greater than or equal to {MinValue}.");
                }

                if (MaxValue != null)
                {
                    object max = ConvertToType(MaxValue, valueType);
                    if (fromValue is IComparable c3 && fromValue != null && c3.CompareTo(max) > 0)
                        return new ValidationResult($"{validationContext.MemberName}: 'From' value must be less than or equal to {MaxValue}.");
                    if (toValue is IComparable c4 && toValue != null && c4.CompareTo(max) > 0)
                        return new ValidationResult($"{validationContext.MemberName}: 'To' value must be less than or equal to {MaxValue}.");
                }
            }
            catch (Exception)
            {
                return new ValidationResult($"{validationContext.MemberName}: Could not compare values using type {valueType.Name}.");
            }
        }

        return ValidationResult.Success;
    }

    private static object ConvertToType(object value, Type targetType)
    {
        if (targetType == typeof(DateTime))
            return Convert.ToDateTime(value, CultureInfo.InvariantCulture);
        if (targetType == typeof(TimeSpan))
            return TimeSpan.Parse(value.ToString()!, CultureInfo.InvariantCulture);
        if (targetType.IsEnum)
            return Enum.Parse(targetType, value.ToString()!);
        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }
}


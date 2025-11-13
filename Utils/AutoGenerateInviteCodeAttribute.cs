namespace RealTimeCollaborativeApp.Utils;

using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class AutoGenerateInviteCodeAttribute : ValidationAttribute
{
    private readonly int _length;
    private readonly string _chars;

    public AutoGenerateInviteCodeAttribute(int length = 6, string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789qwertyuiopasdfghjklzxcvbnm@#$")
    {
        _length = length;
        _chars = chars;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var db = validationContext.GetService(typeof(DbContext)) as DbContext;
        if (db == null)
        {
            // If no DbContext available, just generate code (validation in controller)
            var prop = validationContext.ObjectType.GetProperty(validationContext.MemberName);
            prop?.SetValue(validationContext.ObjectInstance, GenerateCode(_length, _chars));
            return ValidationResult.Success;
        }

        var entityType = validationContext.ObjectType;
        var property = entityType.GetProperty(validationContext.MemberName, BindingFlags.Public | BindingFlags.Instance);
        string currentValue = value?.ToString();

        if (string.IsNullOrEmpty(currentValue))
        {
            string newCode;
            bool exists;
            int attempt = 0;
            const int maxRetries = 5;

            // Use reflection-friendly way to call Set<TEntity>()
            var dbSetMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes);
            var genericDbSetMethod = dbSetMethod.MakeGenericMethod(entityType);
            var dbSet = genericDbSetMethod.Invoke(db, null);

            do
            {
                if (attempt++ > maxRetries)
                    throw new ValidationException("Failed to generate a unique invite code after multiple attempts.");

                newCode = GenerateCode(_length, _chars);

                // Execute dynamically using LINQ
                var anyMethod = typeof(Queryable).GetMethods()
                    .First(m => m.Name == "Any" && m.GetParameters().Length == 2)
                    .MakeGenericMethod(entityType);

                var parameter = Expression.Parameter(entityType, "x");
                var propertyExpr = Expression.Property(parameter, property);
                var equals = Expression.Equal(propertyExpr, Expression.Constant(newCode));
                var lambda = Expression.Lambda(equals, parameter);

                exists = (bool)anyMethod.Invoke(null, new[] { dbSet, lambda });
            }
            while (exists);

            property!.SetValue(validationContext.ObjectInstance, newCode);
        }

        return ValidationResult.Success;
    }

    public static string GenerateCode(int length, string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789qwertyuiopasdfghjklzxcvbnm@#$")
    {
        var bytes = RandomNumberGenerator.GetBytes(length);
        var result = new char[length];
        for (int i = 0; i < length; i++)
            result[i] = chars[bytes[i] % chars.Length];
        return new string(result);
    }
}

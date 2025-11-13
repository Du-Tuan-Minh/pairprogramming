using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Dtos;
using System.Linq.Expressions;

namespace RealTimeCollaborativeApp.Utils;

public static class PaginationExtensions
{
    // Use for controller
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PaginationDto paginationDto)
    {
        var totalCount = await query.Select(s => 1 ).CountAsync();

        var items = await query
            .Skip((paginationDto.Page - 1) * paginationDto.PageSize)
            .Take(paginationDto.PageSize)
            .ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = paginationDto.Page,
            PageSize = paginationDto.PageSize
        };
    }

    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
    this IQueryable<T> query,
    int page, int pageSize)
    {
        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public static IQueryable<T> ApplyRangeFilter<T, TValue>(
            this IQueryable<T> query,
            RangeDto<TValue>? range,
            Expression<Func<T, TValue?>> property)
            where TValue : struct, IComparable<TValue>
    {
        if (range == null)
            return query;

        var parameter = property.Parameters.First();
        var body = property.Body;

        // If entity property is nullable, we need to access its Value
        Expression valueExpr = body;
        if (body.Type == typeof(TValue?))
            valueExpr = Expression.Property(body, "Value");

        // Exclude null entity values before comparing
        Expression notNullExpr = Expression.NotEqual(body, Expression.Constant(null, body.Type));

        if (range.From.HasValue)
        {
            var fromExpr = Expression.Constant(range.From.Value);
            var greaterThanOrEqual = Expression.GreaterThanOrEqual(valueExpr, fromExpr);
            var lambda = Expression.Lambda<Func<T, bool>>(
                Expression.AndAlso(notNullExpr, greaterThanOrEqual),
                parameter);
            query = query.Where(lambda);
        }

        if (range.To.HasValue)
        {
            var toExpr = Expression.Constant(range.To.Value);
            var lessThanOrEqual = Expression.LessThanOrEqual(valueExpr, toExpr);
            var lambda = Expression.Lambda<Func<T, bool>>(
                Expression.AndAlso(notNullExpr, lessThanOrEqual),
                parameter);
            query = query.Where(lambda);
        }

        return query;
    }

    // Optional: support non-nullable entity property directly
    public static IQueryable<T> ApplyRangeFilter<T, TValue>(
        this IQueryable<T> query,
        RangeDto<TValue>? range,
        Expression<Func<T, TValue>> property)
        where TValue : struct, IComparable<TValue>
    {
        if (range == null)
            return query;

        if (range.From.HasValue)
            query = query.Where(Expression.Lambda<Func<T, bool>>(
                Expression.GreaterThanOrEqual(property.Body, Expression.Constant(range.From.Value)),
                property.Parameters));

        if (range.To.HasValue)
            query = query.Where(Expression.Lambda<Func<T, bool>>(
                Expression.LessThanOrEqual(property.Body, Expression.Constant(range.To.Value)),
                property.Parameters));

        return query;
    }
}



//###Services
//    public async Task<PagedResult<UserDto>> GetUsersAsync(int page, int pageSize)
//{
//    var query = _context.Users
//        .OrderBy(u => u.Id)
//        .Select(u => new UserDto
//        {
//            Id = u.Id,
//            Name = u.Name,
//            Email = u.Email
//        });

//    return await query.ToPagedResultAsync(page, pageSize);
//}

//### controller
//    [HttpGet]
//    public async Task<IActionResult> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
//    {
//        var result = await _userService.GetUsersAsync(page, pageSize);
//        return Ok(result);
//    }

//### result
//{
//  "items": [
//    { "id": 1, "name": "Alice", "email": "alice@mail.com" },
//    { "id": 2, "name": "Bob", "email": "bob@mail.com" }
//  ],
//  "totalCount": 25,
//  "page": 1,
//  "pageSize": 2,
//  "totalPages": 13,
//  "hasPrevious": false,
//  "hasNext": true
//}



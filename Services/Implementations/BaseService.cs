using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using RealTimeCollaborativeApp.Dtos;
using RealTimeCollaborativeApp.Utils;
using RealTimeCollaborativeApp.Services.Interfaces;
using RealTimeCollaborativeApp.Repositories.RepositoryManager;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using RealTimeCollaborativeApp.Engines.Filter;

namespace RealTimeCollaborativeApp.Services.Implementations;

public class BaseService<TEntity, TListDto, TDetailDto, TCreateDto, TUpdateDto> 
    : IBaseService<TListDto, TDetailDto, TCreateDto, TUpdateDto> where TEntity : class
{
    protected readonly IUnitOfWork _uow;
    protected readonly IRepository<TEntity> _repository;
    protected readonly ILogger _logger;
    protected readonly IMapper _mapper;
    protected readonly IHttpContextAccessor _httpContextAccessor;
    private Type _filterType;


    public BaseService(
        IUnitOfWork uow,
        ILogger logger,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor
        )
    {
        _uow = uow;
        _logger = logger;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;

        // Try to find I{Entity}Repository interface
        var repoInterface = GetRepositoryInterface<TEntity>();

        if (repoInterface != null)
        {
            // Dynamically call _uow.GetRepository<IUserRepository>()
            var method = typeof(IUnitOfWork).GetMethod("GetRepository");
            var genericMethod = method!.MakeGenericMethod(repoInterface);
            var repository = genericMethod.Invoke(_uow, null);

            _repository = (IRepository<TEntity>)repository!;
            _logger.LogInformation($"Using custom repository: {repoInterface.Name}");
        }
        else
        {
            _logger.LogError($"Cant find {typeof(TEntity).Name}");
        }
    }


    public virtual async Task<TDetailDto?> GetByIdAsync(object id)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<TDetailDto?>(entity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting {typeof(TEntity).Name} by id");
            throw;
        }
    }

    public virtual async Task<IEnumerable<TListDto>> GetAllAsync()
    {
        try
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TListDto>>(entities);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting all {typeof(TEntity).Name}");
            throw;
        }
    }

    public virtual async Task AddAsync(TCreateDto entity)
    {
        try
        {
            var entityMapped = _mapper.Map<TEntity>(entity);
            await _repository.AddAsync(entityMapped);
            await _uow.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error adding {typeof(TEntity).Name}");
            throw;
        }
    }

    public virtual async Task UpdateAsync(object id, TUpdateDto dto)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"{typeof(TEntity).Name} not found");
            }
            _mapper.Map(dto, entity);
            _repository.Update(entity);
            await _uow.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating {typeof(TEntity).Name}");
            throw;
        }
    }

    public virtual async Task<bool> DeleteAsync(object id)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                _repository.Remove(entity);
                await _uow.SaveChangesAsync();
                return true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error deleting {typeof(TEntity).Name}");
        }
        return false;
    }

    private static Type? GetRepositoryInterface<TEntity>() where TEntity : class
    {
        var entityType = typeof(TEntity);
        var baseRepoType = typeof(IRepository<>).MakeGenericType(entityType);

        var allInterfaces = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(a =>
            {
                try { return a.GetTypes(); }
                catch (ReflectionTypeLoadException ex)
                {
                    return ex.Types.Where(t => t != null)!;
                }
            })
            .Where(t => t.IsInterface && !t.IsGenericType);

        // Find any interface that inherits from IRepository<TEntity>
        var repoInterface = allInterfaces
            .FirstOrDefault(t => t.GetInterfaces().Any(i => i == baseRepoType));

        return repoInterface; // e.g. typeof(IUserRepository)
    }

    // get current user id
    public virtual Guid GetCurrentUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            _logger.LogError("HttpContext is null");
            throw new UnauthorizedAccessException("HttpContext is null");
        }

        // Try multiple claim types in order of priority
        var userIdClaim = httpContext.User?.FindFirst("sub")?.Value
                       ?? httpContext.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? httpContext.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            _logger.LogError("User ID claim is missing. Available claims: {Claims}", 
                string.Join(", ", httpContext.User?.Claims?.Select(c => $"{c.Type}={c.Value}") ?? new List<string>()));
            throw new UnauthorizedAccessException("User ID claim is missing or invalid.");
        }

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogError("User ID claim cannot be parsed to Guid: {UserIdClaim}", userIdClaim);
            throw new UnauthorizedAccessException("User ID claim is invalid format.");
        }

        _logger.LogInformation("Current user ID resolved: {UserId}", userId);
        return userId;
    }

    public virtual PaginationDto GetPagingQuery()
    {
        var query = _httpContextAccessor.HttpContext?.Request?.Query;

        int.TryParse(query?["page"], out var page);
        int.TryParse(query?["pageSize"], out var size);

        return new PaginationDto
        {
            Page = page <= 0 ? 1 : page,
            PageSize = size <= 0 ? 10 : size,
        };
    }

    public void SetFilterType(Type filter)
    {
        _filterType = filter;
    }
    public virtual async Task<PagedResult<TListDto>> GetFilterList(QueryRequest request)
    {
        try
        {
            var queryable = _repository.GetAllAsQueryable();

            // Get the generic method definition for ApplySmartQuery
            var method = typeof(DynamicQueryEngine)
                .GetMethod(nameof(DynamicQueryEngine.ApplySmartQuery), BindingFlags.Static | BindingFlags.Public);

            // Make the generic method with actual type arguments
            var genericMethod = method!.MakeGenericMethod(typeof(TEntity), _filterType);

            // Invoke the method dynamically
            var filtered = (IQueryable<TEntity>)genericMethod.Invoke(null, new object[] { queryable, request })!;

            // Now you can inspect or print the final LINQ query
            //_logger.LogInformation(filtered.Expression); // shows built expression tree
            // Or in EF Core:
            _logger.LogInformation(filtered.ToQueryString());

            // Execute pagination
            //var total = await filtered.CountAsync();
            var items = await filtered.ToPagedResultAsync(request.Page, request.Size);

            return _mapper.Map<PagedResult<TListDto>>(items);
        }
        catch (Exception ex) {
            _logger.LogError($"{ex.Message}");
            throw new Exception(ex.Message);
        }
    }
}

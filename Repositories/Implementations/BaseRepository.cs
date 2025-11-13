
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using System;
using System.Linq.Expressions;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class BaseRepository<T> : IRepository<T> where T : class
{
    protected readonly PairProgrammingDbContext _context;
    protected readonly DbSet<T> _dbSet;
    protected readonly ILogger<T> _logger;

    public BaseRepository(PairProgrammingDbContext context, ILogger<T> logger)
    {
        _context = context;
        _dbSet = context.Set<T>();
        _logger = logger;
    }

    public virtual async Task<T?> GetByIdAsync(object id) =>
        await _dbSet.FindAsync(id);

    public virtual async Task<IEnumerable<T>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        await _dbSet.Where(predicate).ToListAsync();

    public virtual async Task AddAsync(T entity) =>
        await _dbSet.AddAsync(entity);

    public virtual async Task AddRangeAsync(IEnumerable<T> entities) =>
        await _dbSet.AddRangeAsync(entities);

    public virtual void Update(T entity) =>
        _dbSet.Update(entity);

    public virtual void Remove(T entity) =>
        _dbSet.Remove(entity);

    public virtual void RemoveRange(IEnumerable<T> entities) =>
        _dbSet.RemoveRange(entities);

    public virtual async Task<int> SaveChangesAsync() =>
        await _context.SaveChangesAsync();

    public virtual IQueryable<T> GetAllAsQueryable()
    {
        return _dbSet;
    }
    public virtual IQueryable<T> FindAsQueryable(Expression<Func<T, bool>> predicate)
    {
        return _dbSet.Where(predicate);
    }
}

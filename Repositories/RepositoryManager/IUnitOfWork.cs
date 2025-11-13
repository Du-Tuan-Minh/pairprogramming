using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Data;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.RepositoryManager;

public interface IUnitOfWork
{
    TRepository GetRepository<TRepository>();
    //IRepository<TEntity> Repository<TEntity>() where TEntity : class;

    PairProgrammingDbContext GetContext();

    Task<int> SaveChangesAsync();
    int SaveChanges();

    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

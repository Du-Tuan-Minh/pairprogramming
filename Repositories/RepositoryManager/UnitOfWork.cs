using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Repositories.Implementations;
using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.RepositoryManager
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PairProgrammingDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        private readonly ConcurrentDictionary<Type, object> _repositories = new();
        private IDbContextTransaction _transaction;
        private ILogger<UnitOfWork> _logger;

        public UnitOfWork(PairProgrammingDbContext context, IServiceProvider serviceProvider, ILogger<UnitOfWork> logger)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            _logger = logger;
            _transaction = null!;
        }

        // Get the ApplicationDbContext
        public PairProgrammingDbContext GetContext() => _context;

        // Get a custom repository registered in DI
        public TRepository GetRepository<TRepository>()
        {
            var type = typeof(TRepository);
            if (!_repositories.ContainsKey(type))
            {
                var repo = _serviceProvider.GetService<TRepository>();
                if (repo == null)
                    throw new Exception($"Repository not registered for {type.Name}");

                _repositories.TryAdd(type, repo);
            }

            return (TRepository)_repositories[type];
        }


        public async Task<int> SaveChangesAsync() =>
            await _context.SaveChangesAsync();

        public async Task BeginTransactionAsync() =>
            _transaction ??= await _context.Database.BeginTransactionAsync();

        public async Task CommitTransactionAsync()
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null!;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null!;
            }
        }

        public void Dispose()
        {
            _context.Dispose();
            _transaction?.Dispose();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}

//###elif### Example usage of UnitOfWork and repositories in a service layer
//public class UserService
//{
//    private readonly IUnitOfWork _uow;

//    public UserService(IUnitOfWork uow)
//    {
//        _uow = uow;
//    }

//    public async Task<User?> GetByEmail(string email)
//    {
//        var userRepo = _uow.GetRepository<IUserRepository>();
//        return await userRepo.GetByEmailAsync(email); // custom query
//    }

//    public async Task<IEnumerable<Product>> GetAllProducts()
//    {
//        var productRepo = _uow.Repository<Product>(); // generic repository
//        return await productRepo.GetAllAsync();
//    }

//    public async Task AddUserWithTransaction(User user, Product product)
//    {
//        await _uow.BeginTransactionAsync();

//        try
//        {
//            var userRepo = _uow.GetRepository<IUserRepository>();
//            await userRepo.AddAsync(user);

//            var productRepo = _uow.Repository<Product>();
//            await productRepo.AddAsync(product);

//            await _uow.CommitTransactionAsync();
//        }
//        catch
//        {
//            await _uow.RollbackTransactionAsync();
//            throw;
//        }
//    }
//}

using System.Reflection;

namespace RealTimeCollaborativeApp.Utils;

public static class ServiceRegistration
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly(); // or specify your data assembly

        // Find all classes that end with "Repository"
        var repositoryTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Repository"))
            .ToList();

        foreach (var implementationType in repositoryTypes)
        {
            // Find interface implemented by repository (e.g., IProductRepository)
            var interfaceType = implementationType.GetInterface($"I{implementationType.Name}");
            if (interfaceType != null)
            {
                services.AddScoped(interfaceType, implementationType);
                Console.WriteLine($"✅ Registered {interfaceType.Name} → {implementationType.Name}");
            }
            else
            {
                Console.WriteLine($"⚠️ No interface found for {implementationType.Name}");
            }
        }

        return services;
    }

    public static IServiceCollection AddUnitOfWork(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var unitOfWorkType = assembly.GetTypes()
            .FirstOrDefault(t => t.IsClass && !t.IsAbstract && t.Name == "UnitOfWork");

        var iUnitOfWorkType = unitOfWorkType?.GetInterface("IUnitOfWork");

        if (unitOfWorkType != null && iUnitOfWorkType != null)
        {
            services.AddScoped(iUnitOfWorkType, unitOfWorkType);
            Console.WriteLine($"✅ Registered {iUnitOfWorkType.Name} → {unitOfWorkType.Name}");
        }
        else
        {
            Console.WriteLine("⚠️ UnitOfWork not found or interface missing");
        }

        return services;
    }
}

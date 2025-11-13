

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RealTimeCollaborativeApp.ExternalServices;
using RealTimeCollaborativeApp.Repositories.RepositoryManager;
using RealTimeCollaborativeApp.Services.Implementations;
using RealTimeCollaborativeApp.Services.Interfaces;
using RealTimeCollaborativeApp.Utils;

namespace RealTimeCollaborativeApp.Services.ServiceManager
{

    public class ServiceManager : IServiceManager
    {
        private readonly ILogger<ServiceManager> _logger;
        private readonly IConfiguration _config;

        public ServiceManager(IUnitOfWork uow, ILogger<ServiceManager> logger,
            IMapper mapper, IConfiguration config,
            IExternalServiceManager externalServiceManager,
            IHttpContextAccessor httpContextAccessor, IJwtUtils jwt)
        {
            _logger = logger;
            _config = config;

            _logger.LogInformation("✅ ServiceManager initialized");
        }   
    }
}
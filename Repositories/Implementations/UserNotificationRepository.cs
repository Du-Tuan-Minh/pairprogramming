
using RealTimeCollaborativeApp.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Models;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class UserNotificationRepository : BaseRepository<UserNotification>, IUserNotificationRepository
{
    public UserNotificationRepository(PairProgrammingDbContext context, ILogger<UserNotification> logger) : base(context, logger)
    {
    }
}

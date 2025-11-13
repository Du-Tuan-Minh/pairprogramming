
using RealTimeCollaborativeApp.Repositories.Implementations;
using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Data;
using RealTimeCollaborativeApp.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Repositories.Implementations;

public class NotificationRepository : BaseRepository<Notification>, INotificationRepository
{
    public NotificationRepository(PairProgrammingDbContext context, ILogger<Notification> logger) : base(context, logger)
    {
    }
}

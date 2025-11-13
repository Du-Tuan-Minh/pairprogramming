using Microsoft.EntityFrameworkCore;

namespace RealTimeCollaborativeApp.Data;

public class LoggingDbContext : DbContext
{
    public LoggingDbContext(DbContextOptions<LoggingDbContext> options) : base(options)
    {

    }

    // For production logging
    public DbSet<LogEntry> Logs { get; set; }  // Serilog will use this
    // Define your DbSets (tables) here
    // public DbSet<YourEntity> YourEntities { get; set; }
}

public class LogEntry
{
    public int Id { get; set; }
    public string Message { get; set; }
    public string Level { get; set; }
    public DateTime TimeStamp { get; set; }
}

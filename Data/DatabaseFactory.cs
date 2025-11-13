
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace RealTimeCollaborativeApp.Data
{
    // Factory dùng cho lệnh EF Core CLI
    public class PairProgrammingDbContextFactory : IDesignTimeDbContextFactory<PairProgrammingDbContext>
    {
        public PairProgrammingDbContext CreateDbContext(string[] args)
        {
            // Tìm file appsettings.json từ thư mục gốc solution
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "RealTimeCollaborativeApp");
            var appSettingsPath = Path.Combine(basePath, "appsettings.json");

            if (!File.Exists(appSettingsPath))
            {
                // Nếu không tồn tại, fallback về current directory
                basePath = Directory.GetCurrentDirectory();
            }

            // Nạp file cấu hình
            var config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            // Lấy connection string
            var connectionString = config.GetConnectionString("PairProgrammingDb");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Missing connection string 'PairProgrammingDb' in appsettings.json");

            // Khởi tạo DbContext
            var optionsBuilder = new DbContextOptionsBuilder<PairProgrammingDbContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new PairProgrammingDbContext(optionsBuilder.Options);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PlanIn.DataAccess.EF.Contexts
{
    /// <summary>
    /// Design-time factory for EF Core migrations
    /// This allows migrations to work with environment-specific connection strings
    /// </summary>
    public class BaseContextFactory : IDesignTimeDbContextFactory<BaseContext>
    {
        public BaseContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BaseContext>();

            // 1. İlk önce environment variable'dan connection string almayı dene
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

            // 2. Eğer yoksa, appsettings.json'dan oku (local development için)
            if (string.IsNullOrEmpty(connectionString))
            {
                // API projesinin dizinini bul
                var apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "PlanInAPI");
                
                // Eğer DataAccess projesindeyse
                if (!Directory.Exists(apiProjectPath))
                {
                    apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "PlanInAPI");
                }

                var configuration = new ConfigurationBuilder()
                    .SetBasePath(apiProjectPath)
                    .AddJsonFile("appsettings.json", optional: false)
                    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
                    .AddEnvironmentVariables()
                    .Build();

                connectionString = configuration.GetConnectionString("DefaultConnection");
            }

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found. " +
                    "Please set ConnectionStrings__DefaultConnection environment variable or configure appsettings.json");
            }

            optionsBuilder.UseSqlServer(connectionString);

            return new BaseContext(optionsBuilder.Options);
        }
    }
}

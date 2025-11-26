using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace SmartBook.Infrastructure.Persistence
{
    public class SmartBookDbContextFactory : IDesignTimeDbContextFactory<SmartBookDbContext>
    {
        public SmartBookDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SmartBookDbContext>();

            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "SmartBook.Api");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("MySql");

            optionsBuilder.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            );

            return new SmartBookDbContext(optionsBuilder.Options);
        }
    }
}

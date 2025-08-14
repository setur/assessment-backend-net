using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace ContactService.Infrastructure.Persistence
{
    public class ContactServiceDbContextFactory : IDesignTimeDbContextFactory<ContactServiceDbContext>
    {
        public ContactServiceDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../ContactService.API"))
                .AddJsonFile("appsettings.Development.json")
                .Build();

            var builder = new DbContextOptionsBuilder<ContactServiceDbContext>();
            var connectionString = configuration.GetConnectionString("PostgreSql");

            builder.UseNpgsql(connectionString);

            return new ContactServiceDbContext(builder.Options);
        }
    }
}
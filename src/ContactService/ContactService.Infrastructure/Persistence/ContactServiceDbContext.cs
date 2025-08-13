using ContactService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ContactService.Infrastructure.Persistence
{
    public class ContactServiceDbContext : DbContext
    {
        public ContactServiceDbContext(DbContextOptions<ContactServiceDbContext> options) : base(options) { }
        public DbSet<Person> Persons { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}

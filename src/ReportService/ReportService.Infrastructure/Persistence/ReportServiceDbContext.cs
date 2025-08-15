using Microsoft.EntityFrameworkCore;
using ReportService.Domain.Entities;
using System.Reflection;

namespace ReportService.Infrastructure.Persistence
{
    public class ReportServiceDbContext : DbContext
    {
        public ReportServiceDbContext(DbContextOptions<ReportServiceDbContext> options) : base(options) { }
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportDetail> ReportDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
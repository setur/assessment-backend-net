using Microsoft.EntityFrameworkCore;
using ReportService.Application.Interfaces;
using ReportService.Domain.Entities;
using ReportService.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReportService.Infrastructure.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ReportServiceDbContext _context;

        public ReportRepository(ReportServiceDbContext context)
        {
            _context = context;
        }

        public async Task<Report> AddAsync(Report entity)
        {
            await _context.Reports.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IReadOnlyList<Report>> GetAllAsync()
        {
            return await _context.Reports.ToListAsync();
        }

        public async Task<Report?> GetByIdAsync(Guid id)
        {
            return await _context.Reports.FindAsync(id);
        }

        public async Task<Report?> GetReportWithDetailsAsync(Guid id)
        {
            return await _context.Reports
                .Include(r => r.ReportDetails)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task UpdateAsync(Report entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        
        public async Task DeleteAsync(Report entity)
        {
            _context.Reports.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
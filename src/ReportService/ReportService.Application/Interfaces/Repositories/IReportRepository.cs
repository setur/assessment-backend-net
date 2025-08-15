using ReportService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReportService.Application.Interfaces
{
    public interface IReportRepository : IGenericRepository<Report>
    {
        Task<Report?> GetReportWithDetailsAsync(Guid id);
    }
}
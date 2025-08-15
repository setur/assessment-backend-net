using MediatR;
using ReportService.Application.DTOs;
using System.Collections.Generic;

namespace ReportService.Application.Features.Queries
{
    public class GetAllReportsQuery : IRequest<ServiceResponse<List<ReportDto>>>
    {
    }
}

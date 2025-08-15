using MediatR;
using ReportService.Application.DTOs;
using System;

namespace ReportService.Application.Features.Queries
{
    public class GetReportDetailQuery : IRequest<ServiceResponse<ReportDetailResponseDto>>
    {
        public Guid Id { get; set; }
    }
}

using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ReportService.Application.Events;
using ReportService.Application.Features.Queries;
using ReportService.Application.Interfaces;
using ReportService.Domain.Entities;
using ReportService.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace ReportService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IMediator _mediator;
        private readonly IReportRepository _reportRepository;

        public ReportsController(IPublishEndpoint publishEndpoint, IMediator mediator, IReportRepository reportRepository)
        {
            _publishEndpoint = publishEndpoint;
            _mediator = mediator;
            _reportRepository = reportRepository;
        }

        [HttpPost]
        public async Task<IActionResult> RequestReport()
        {
            var newReport = new Report
            {
                Id = Guid.NewGuid(),
                RequestDate = DateTime.UtcNow,
                Status = ReportStatus.Preparing
            };

            await _reportRepository.AddAsync(newReport);

            await _publishEndpoint.Publish(new ReportRequestedEvent
            {
                ReportId = newReport.Id
            });

            return Accepted(new { ReportId = newReport.Id });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReports()
        {
            var result = await _mediator.Send(new GetAllReportsQuery());
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportById(Guid id)
        {
            var result = await _mediator.Send(new GetReportDetailQuery { Id = id });
            return new ObjectResult(result) { StatusCode = result.StatusCode };
        }
    }
}
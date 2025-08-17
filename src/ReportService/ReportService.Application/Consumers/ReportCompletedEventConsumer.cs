using AutoMapper;
using MassTransit;
using ReportService.Application.Events;
using ReportService.Application.Interfaces;
using ReportService.Domain.Entities;
using ReportService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReportService.Application.Consumers
{
    public class ReportCompletedEventConsumer : IConsumer<ReportCompletedEvent>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IMapper _mapper;

        public ReportCompletedEventConsumer(IReportRepository reportRepository, IMapper mapper)
        {
            _reportRepository = reportRepository;
            _mapper = mapper;
        }

        public async Task Consume(ConsumeContext<ReportCompletedEvent> context)
        {
            var message = context.Message;
            var report = await _reportRepository.GetByIdAsync(message.ReportId);
            if (report == null) return;

            report.Status = ReportStatus.Completed;
            report.ReportDetails = _mapper.Map<ICollection<ReportDetail>>(message.Details);

            await _reportRepository.UpdateAsync(report);
        }
    }
}
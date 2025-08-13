using ContactService.Application.DTOs;
using System;
using System.Collections.Generic;
namespace ContactService.Application.Events
{
    public class ReportCompletedEvent
    {
        public Guid ReportId { get; set; }
        public List<ReportDetailDto> Details { get; set; } = new();
    }
}
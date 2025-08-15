using System;
using System.Collections.Generic;

namespace ReportService.Application.Events
{
    public class ReportCompletedEvent
    {
        public Guid ReportId { get; set; }
        public List<ReportDetailDto> Details { get; set; } = new();
    }
}
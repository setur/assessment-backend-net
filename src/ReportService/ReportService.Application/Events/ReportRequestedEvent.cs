using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ReportService.Application.Events;

namespace ReportService.Application.Events
{
    public class ReportRequestedEvent
    {
        public Guid ReportId { get; set; }
        public DateTime RequestedAt { get; set; }
    }
}
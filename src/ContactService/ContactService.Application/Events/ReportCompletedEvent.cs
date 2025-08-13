using ContactService.Application.DTOs;
namespace ContactService.Application.Events
{
    public class ReportCompletedEvent
    {
        public Guid ReportId { get; set; }
        public List<ReportDetailDto> Details { get; set; }
    }
}
namespace ReportService.Application.DTOs
{
    public class ReportDetailItemDto
    {
        public string Location { get; set; } = string.Empty;
        public int PersonCount { get; set; }
        public int PhoneNumberCount { get; set; }
    }
}
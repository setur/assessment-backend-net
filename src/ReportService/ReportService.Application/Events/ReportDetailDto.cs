namespace ReportService.Application.Events
{
    public class ReportDetailDto
    {
        public string Location { get; set; } = string.Empty;
        public int PersonCount { get; set; }
        public int PhoneNumberCount { get; set; }
    }
}

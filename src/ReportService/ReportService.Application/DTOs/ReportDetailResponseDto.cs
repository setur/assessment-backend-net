using System;
using System.Collections.Generic;
namespace ReportService.Application.DTOs
{
    public class ReportDetailResponseDto
    {
         public Guid Id { get; set; }
         public DateTime RequestDate { get; set; }
         public string Status { get; set; } = string.Empty;
         public List<ReportDetailItemDto> Details { get; set; } = new();
    }
}
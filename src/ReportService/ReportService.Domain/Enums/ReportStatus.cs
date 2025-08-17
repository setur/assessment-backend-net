using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ReportService.Domain.Enums
{
    public enum ReportStatus
    {
        Pending = 0,
        Preparing = 1,
        Completed = 2,
        Failed = 3
    }
}
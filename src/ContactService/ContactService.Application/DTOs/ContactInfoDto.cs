using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContactService.Application.DTOs
{
    public enum InfoTypeDto { PhoneNumber, Email, Location }
    public class ContactInfoDto
    {
        public Guid Id { get; set; }
        public InfoTypeDto InfoType { get; set; }
        public string InfoContent { get; set; }
    }
}
using System;
using System.Collections.Generic;
namespace ContactService.Application.DTOs
{
    public class PersonDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public List<ContactInfoDto> ContactInfos { get; set; } = new();
    }
}
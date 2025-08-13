using System;
using System.Collections.Generic;

namespace ContactService.Domain.Entities
{
    public class Person
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Company { get; set; }
        public virtual ICollection<ContactInfo> ContactInfos { get; set; } = new List<ContactInfo>();
    }
}

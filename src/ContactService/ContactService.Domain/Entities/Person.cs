using System;
using System.Collections.Generic;

namespace ContactService.Domain.Entities
{
    public class Person
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public virtual ICollection<ContactInfo> ContactInfos { get; set; } = new List<ContactInfo>();
    }
}

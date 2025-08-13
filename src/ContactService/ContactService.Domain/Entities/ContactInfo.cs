using System;
using ContactService.Domain.Enum;

namespace ContactService.Domain.Entities
{
    public class ContactInfo
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public InfoType InfoType { get; set; }
        public string InfoContent { get; set; } = string.Empty;
        public virtual Person Person { get; set; } = null!;
    }
}
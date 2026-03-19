using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Identity.Application.DTOs
{
    public class AuditLogDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public string Action { get; set; } = default!;
        public string Resource { get; set; } = default!;
        public string? Detail { get; set; }
        public string? IpAddress { get; set; }
        public DateTime Timestamp { get; set; }
    }
}

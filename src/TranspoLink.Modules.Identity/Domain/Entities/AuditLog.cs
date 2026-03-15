using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.SharedKernel.Entities;

namespace TranspoLink.Modules.Identity.Domain.Entities
{
    public class AuditLog :BaseEntity
    {
        public Guid? UserId { get; set; }

        public string Action { get; set; }  

        public string Resource { get; set; }
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

         public string? Detail { get; set; }

        public string? IpAddress { get; set; }
    }
}

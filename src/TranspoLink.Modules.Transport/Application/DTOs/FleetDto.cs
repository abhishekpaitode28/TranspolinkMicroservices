using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class FleetDto
    {
        public Guid Id { get; set; }
        public Guid OperatorID { get; set; }
        public string? VehicleType { get; set; }
        public decimal Capacity { get; set; }

        // We return this as a string so the UI sees "Active" or "Inactive"
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}

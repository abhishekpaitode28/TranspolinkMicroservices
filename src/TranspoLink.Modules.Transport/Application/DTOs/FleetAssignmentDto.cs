using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class FleetAssignmentDto
    {
        public Guid Id { get; set; }

        // The core "Links"
        public Guid FleetID { get; set; }
        public Guid ScheduleID { get; set; }

        // Read-only "Summary" fields (Mapped from Fleet and Schedule)
        // These make the API much more useful for a Frontend developer
        public string? VehicleType { get; set; }
        public string? VehicleStatus { get; set; }
        public DateTime DepartureTime { get; set; }
        public string? RouteName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class LiveFleetResponseDto
    {
        public Guid AssignmentId { get; set; }
        public string VehicleType { get; set; }
        public string RouteName { get; set; } // e.g., "Meerut to Delhi"
        public DateTime ScheduledArrival { get; set; }
        public StatusType FleetStatus { get; set; }
        public StatusType TripStatus { get; set; }
        public bool IsDelayed => TripStatus == StatusType.Delayed;
    }
}

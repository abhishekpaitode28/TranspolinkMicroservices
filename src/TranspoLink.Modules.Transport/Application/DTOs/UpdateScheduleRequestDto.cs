using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class UpdateScheduleRequestDto
    {
        // Maps to TransportID in your entity
        public Guid TransportID { get; set; } // The Route ID
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public StatusType Status { get; set; }
    }
}

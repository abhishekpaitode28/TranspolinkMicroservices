using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class ScheduleDto
    {
        public Guid Id { get; set; }
        public Guid TransportID { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public string Status { get; set; } = string.Empty;

    }
}

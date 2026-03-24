using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class CreateScheduleRequestDto
    {

        public Guid TransportID { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public StatusType Status { get; set; }

    }
}

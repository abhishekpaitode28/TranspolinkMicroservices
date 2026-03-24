using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Application.DTOs
{
    public class TransportRouteDto
    {
        public Guid OperatorID { get; set; }
        public string? Type { get; set; }
        public string? StartPoint { get; set; }
        public string? Endpoint { get; set; }
        public StatusType Status { get; set; }
        public ICollection<ScheduleDto>? Schedules { get; set; }
    }
}

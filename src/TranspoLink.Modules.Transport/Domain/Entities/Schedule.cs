// ScheduleId, RouteId, DepartureTime, ArrivalTime, Status
using System.ComponentModel.DataAnnotations.Schema;
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Domain.Entities
{
    public class Schedule : BaseEntity
    {
      
        public Guid TransportID { get; set; }

        [ForeignKey("TransportID")]
        public TransportRoute? Route { get; set; } 

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        public StatusType Status { get; set; }

        public ICollection<FleetAssignment>? FleetAssignments { get; set; }
    }

}

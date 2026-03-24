// FleetId, OperatorId, VehicleType, Capacity, Status
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Transport.Domain.Entities
{
    public class Fleet:BaseEntity
    {
        public Guid OperatorID { get; set; }
        public string? VehicleType { get; set; }
        public decimal Capacity { get; set; }
        public StatusType Status { get; set; }

        public ICollection<FleetAssignment>? FleetAssignments { get; set; } 
    }

}

// TODO: Implement

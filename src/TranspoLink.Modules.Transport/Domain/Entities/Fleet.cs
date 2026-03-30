// FleetId, OperatorId, VehicleType, Capacity, Status
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink
{
    public class Fleet:BaseEntity
    {
        //public int FleetID { get; set; }
        public int OperatorID { get; set; }
        public string? VehicleType { get; set; }
        public int Capacity { get; set; }
        public StatusType Status { get; set; }
    }

}

// TODO: Implement

// RouteId, OperatorId, Type, StartPoint, EndPoint, Status
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink
{

    public class TransportRoute: BaseEntity
    {
      

        public int OperatorID { get; set; }

        public string? Type { get; set; }

        public string? StartPoint { get; set; }

        public string? Endpoint { get; set; }

        public StatusType Status { get; set; }

        public ICollection<Schedule>? Schedules { get; set; }
    }

}

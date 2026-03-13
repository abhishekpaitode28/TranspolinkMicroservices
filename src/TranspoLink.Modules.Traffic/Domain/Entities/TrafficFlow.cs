<<<<<<< HEAD
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Entities;

public class TrafficFlow : BaseEntity
{

	public Guid SegmentId { get; set; }

	
=======

using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Domain.Entities;

public class TrafficFlow : BaseEntity
{
	public Guid SegmentId { get; set; }

>>>>>>> Road_&_Traffic_Flow_Monitoring
	public virtual RoadSegment RoadSegment { get; set; } = null!;

	public int Volume { get; set; } 

	public double Speed { get; set; } 

	public DateTime ObservationDate { get; set; } = DateTime.UtcNow;

	public StatusType Status { get; set; } = StatusType.Active;
}
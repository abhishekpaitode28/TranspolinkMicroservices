<<<<<<< HEAD
using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Entities;
=======

using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Domain.Entities;
>>>>>>> Road_&_Traffic_Flow_Monitoring

public class RoadSegment : BaseEntity
{
	public string Location { get; set; } = string.Empty;

<<<<<<< HEAD
	public double Length { get; set; } 
	public StatusType Status { get; set; } = StatusType.Active;

	
	public virtual ICollection<TrafficFlow> TrafficFlows { get; set; } = new List<TrafficFlow>();
=======
	public double Length { get; set; } // In kilometers or miles

	
	public StatusType Status { get; set; } = StatusType.Active;

	public virtual ICollection<TrafficFlow> TrafficFlows { get; set; } = [];
>>>>>>> Road_&_Traffic_Flow_Monitoring
}
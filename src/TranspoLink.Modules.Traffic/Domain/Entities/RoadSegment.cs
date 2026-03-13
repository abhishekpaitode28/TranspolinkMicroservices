using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Entities;

public class RoadSegment : BaseEntity
{
	public string Location { get; set; } = string.Empty;

	public double Length { get; set; } 
	public StatusType Status { get; set; } = StatusType.Active;

	
	public virtual ICollection<TrafficFlow> TrafficFlows { get; set; } = new List<TrafficFlow>();
}
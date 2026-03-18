
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Domain.Entities;

public class RoadSegment : BaseEntity
{
	public string Location { get; set; } = string.Empty;

	public double Length { get; set; } // In kilometers or miles

	
	public StatusType Status { get; set; } = StatusType.Active;

	public virtual ICollection<TrafficFlow> TrafficFlows { get; set; } = [];
}

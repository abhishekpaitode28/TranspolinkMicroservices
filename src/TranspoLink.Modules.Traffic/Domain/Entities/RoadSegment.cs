// SegmentId, Location, Length (km), Status
using TranspoLink.SharedKernel.Entities;

namespace TranspoLink.Modules.Traffic.Domain.Entities
{
	public class RoadSegment : BaseEntity
	{
		public string Location { get; set; } = null!;
		public decimal Length { get; set; }
		public RoadStatus Status { get; set; }

	}

	public enum RoadStatus
	{
		Open = 0,
		Closed = 1,
		UnderMaintenance = 2
	}
}
using System.ComponentModel.DataAnnotations.Schema;
using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.SharedKernel.Entities;

namespace TranspoLink.Modules.Traffic.Domain.Entities
{
	public class TrafficFlow : BaseEntity
	{
		public Guid SegmentId { get; set; }
		[ForeignKey("SegmentId")]
		public RoadSegment Segment { get; set; } = null!;
		public int Volume { get; set; }
		public decimal Speed { get; set; }
		public DateTime Date { get; set; }
		public TrafficStatus status {  get; set; }

	}

	public enum TrafficStatus
	{
		Normal = 0,
		Congested = 1,
		Blocked = 2
	}

}
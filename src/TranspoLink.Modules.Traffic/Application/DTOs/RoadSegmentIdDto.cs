using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Traffic.Application.DTOs
{
	public class RoadSegmentIdDto
	{
		public string Location { get; set; } = string.Empty;
		public double Length { get; set; }
		public StatusType Status { get; set; } = StatusType.Active;
	}
}

using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Traffic.Application.DTOs
{
	public class TrafficFlowFilterDto
	{
		public Guid? RoadSegmentId { get; set; }
		public DateTime? Date { get; set; }
		public DateTime? StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public string? Status { get; set; }
	}
}

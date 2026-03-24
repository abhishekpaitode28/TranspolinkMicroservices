using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Traffic.Application.DTOs
{
	public class TrafficFlowDto
	{
		public Guid Id { get; set; }          
		public Guid RoadSegmentId { get; set; }
		public int Volume { get; set; }
		public double Speed { get; set; }
		public DateTime ObservationDate { get; set; }
		public string Status { get; set; }
	}
}

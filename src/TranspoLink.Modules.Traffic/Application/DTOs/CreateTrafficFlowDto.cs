using System;
using System.Collections.Generic;
using System.Text;

namespace TranspoLink.Modules.Traffic.Application.DTOs
{
	public class CreateTrafficFlowDto
	{
		public Guid RoadSegmentId { get; set; }
		public int Volume {  get; set; }
		public decimal Speed { get; set; }
		public DateTime Date { get; set; }
	}
}

namespace TranspoLink.Modules.Compliance.Application.DTOs
{
	public class IncidentInfoDto
	{
		public Guid Id { get; set; }
		public int Type { get; set; }  // IncidentType enum value
		public string Location { get; set; } = string.Empty;
		public int Status { get; set; }  // StatusType enum value
		public DateTime Date { get; set; }
	}
}
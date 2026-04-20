namespace TranspoLink.Modules.Compliance.Application.DTOs
{
	public class AuditDto
	{
		public Guid Id { get; set; }
		public Guid OfficerId { get; set; }
		public string? Scope { get; set; }
		public string? Status { get; set; }
		public string? Findings { get; set; }
		public DateTime AuditDate { get; set; }

		public string OfficerName { get; set; } = "Unknown";
		public string OfficerRole { get; set; } = "Unknown";

		public List<ComplianceRecordDto> Records { get; set; } = new();
	}
}
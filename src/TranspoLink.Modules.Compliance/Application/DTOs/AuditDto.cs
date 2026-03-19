public class AuditDto
{
	public Guid Id { get; set; }
	public Guid OfficerId { get; set; }
	public string? Scope { get; set; }
	public string? Status { get; set; }
	public DateTime AuditDate { get; set; }
	// The Relationship: List of records inside the Audit DTO
	public List<ComplianceRecordDto> Records { get; set; } = new();
	public string? Findings { get; internal set; }
}
public class UpdateAuditRequest
{
	public string? Findings { get; set; }

	// Using int here to receive from JSON, will map to StatusType enum in service
	public int Status { get; set; }
}
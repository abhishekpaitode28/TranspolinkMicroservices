public class CreateAuditRequest
{
	public Guid OfficerId { get; set; }
	public string? Scope { get; set; }
	public int Status { get; set; }
}


public class ComplianceRecordDto
{
	public Guid Id { get; set; }
	public Guid EntityId { get; set; }
	public string? Type { get; set; }
	public string? Result { get; set; }
	public string? Notes { get; set; } = string.Empty;	
}
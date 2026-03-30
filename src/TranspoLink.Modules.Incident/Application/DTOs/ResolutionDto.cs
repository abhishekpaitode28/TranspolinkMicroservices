using TranspoLink.Modules.Incident.Domain.Enums;

namespace TranspoLink.Modules.Incident.Application.DTOs;

public class ResolutionDto
{
	public Guid Id { get; set; }
	public Guid IncidentId { get; set; }
	public Guid OfficerId { get; set; }
	public string Actions { get; set; } = string.Empty;
	public DateTime Date { get; set; }
	public ResolutionStatus Status { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
}

public class CreateResolutionDto
{
	public string Actions { get; set; } = string.Empty;
	public DateTime Date { get; set; }
}

public class UpdateResolutionDto
{
	public string Actions { get; set; } = string.Empty;
	public DateTime Date { get; set; }
}

public class UpdateResolutionStatusDto
{
	public ResolutionStatus Status { get; set; }
}
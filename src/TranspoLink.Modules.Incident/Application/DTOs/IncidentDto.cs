using TranspoLink.Modules.Incident.Domain.Enums;

namespace TranspoLink.Modules.Incident.Application.DTOs;

public class IncidentDto
{
	public Guid Id { get; set; }
	public Guid ReporterId { get; set; }
	public IncidentType Type { get; set; }
	public string Location { get; set; } = string.Empty;
	public DateTime Date { get; set; }
	public IncidentStatus Status { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }
}

public class CreateIncidentDto
{
	public IncidentType Type { get; set; }
	public string Location { get; set; } = string.Empty;
	public DateTime Date { get; set; }
}

public class UpdateIncidentDto
{
	public IncidentType Type { get; set; }
	public string Location { get; set; } = string.Empty;
	public DateTime Date { get; set; }
}

public class UpdateIncidentStatusDto
{
	public IncidentStatus Status { get; set; }
}

public class IncidentStatisticsDto
{
	public int TotalIncidents { get; set; }
	public List<TypeCountDto> ByType { get; set; } = [];
	public List<StatusCountDto> ByStatus { get; set; } = [];
}

public class TypeCountDto
{
	public string Type { get; set; } = string.Empty;
	public int Count { get; set; }
}

public class StatusCountDto
{
	public string Status { get; set; } = string.Empty;
	public int Count { get; set; }
}
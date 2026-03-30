using TranspoLink.SharedKernel.Entities;using TranspoLink.Modules.Incident.Domain.Enums;

namespace TranspoLink.Modules.Incident.Domain.Entities;

public class Incident : BaseEntity{

  public Guid ReporterId { get; set; }

  public IncidentType Type { get; set; }

  public string Location { get; set; } = string.Empty;

  public DateTime Date { get; set; }

  public IncidentStatus Status { get; set; } = IncidentStatus.Open;       // ← enumpublic virtual ICollection<Resolution> Resolutions { get; set; } = new List<Resolution>();

}
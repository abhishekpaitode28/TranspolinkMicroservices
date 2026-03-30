using TranspoLink.SharedKernel.Entities;using TranspoLink.Modules.Incident.Domain.Enums;

namespace TranspoLink.Modules.Incident.Domain.Entities;

public class Resolution : BaseEntity{

  public Guid IncidentId { get; set; }

  public Guid OfficerId { get; set; }

  public string Actions { get; set; } = string.Empty;

  public DateTime Date { get; set; }

  public ResolutionStatus Status { get; set; } = ResolutionStatus.Pending; // ← enumpublic virtual Incident Incident { get; set; } = null!;

}

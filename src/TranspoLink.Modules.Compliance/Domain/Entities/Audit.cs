using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;

namespace TranspoLink.Modules.Compliance.Entities;

public class Audit : BaseEntity
{
	
	
	public Guid OfficerId { get; set; }

	public string? Scope { get; set; } 

	public string? Findings { get; set; }
	public StatusType Status { get; set; }

	public DateTime AuditDate { get; set; }


	
	public virtual ICollection<ComplianceRecord> ComplianceRecords { get; set; } = new List<ComplianceRecord>();
}
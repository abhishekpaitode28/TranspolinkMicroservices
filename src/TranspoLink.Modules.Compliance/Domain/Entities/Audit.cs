<<<<<<< Updated upstream
// AuditId, OfficerId, Scope, Findings, Date, Status
namespace TranspoLink.Modules.Compliance.Domain.Entities;

// TODO: Implement
=======

using System.ComponentModel.DataAnnotations.Schema;
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;
// AuditId, OfficerId, Scope, Findings, Date, Status



namespace TranspoLink.Modules.Compliance.Entities
{
	public class Audit : BaseEntity
	{
		public Guid OfficerId { get; set; }

		public string? Scope { get; set; } 

		public string? Findings { get; set; }
		public StatusType Status { get; set; }

		public DateTime AuditDate { get; set; }

		public virtual ICollection<ComplianceRecord> ComplianceRecords { get; set; } = new List<ComplianceRecord>();
	}
}
>>>>>>> Stashed changes

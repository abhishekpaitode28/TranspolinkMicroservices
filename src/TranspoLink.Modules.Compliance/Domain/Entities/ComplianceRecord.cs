<<<<<<< HEAD
using System.ComponentModel.DataAnnotations.Schema;
using TranspoLink.SharedKernel.Entities;
using TranspoLink.SharedKernel.Enums;
=======
// ComplianceId, EntityId, Type, Result, Date, Notes
namespace TranspoLink.Modules.Compliance.Domain.Entities;
>>>>>>> Road_&_Traffic_Flow_Monitoring

namespace TranspoLink.Modules.Compliance.Entities;

public class ComplianceRecord : BaseEntity
{
	public Guid EntityId { get; set; }

	public string? Type { get; set; }

	public StatusType Result { get; set; }

	public DateTime CheckDate { get; set; }

	public string? Notes { get; set; }

	public Guid? AuditId { get; set; }

	[ForeignKey("AuditId")]
	public virtual Audit? Audit { get; set; }
}
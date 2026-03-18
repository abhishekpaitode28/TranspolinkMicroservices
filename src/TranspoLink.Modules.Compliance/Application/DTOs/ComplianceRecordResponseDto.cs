using System;

namespace TranspoLink.Modules.Compliance.Application.DTOs
{
	public class ComplianceRecordResponseDto
	{
		public Guid Id { get; set; }

		
		public Guid AuditId { get; set; }

	
		public Guid EntityId { get; set; }

		public string? Type { get; set; } // Incident / Transport

		public string? Result { get; set; } // Pass / Fail

		public string? Notes { get; set; }

		public DateTime Date { get; set; }
	}
}

	public class NewComplianceRecordRequest
	{
		public Guid AuditId { get; set; } // Link to the parent Audit
		public Guid EntityId { get; set; } // The ID of the Incident/Fleet being checked
		public string? Type { get; set; } // e.g., "Incident" or "Fleet"
		public string? Result { get; set; } // e.g., "Pass" or "Fail"
		public string? Notes { get; set; }
	}

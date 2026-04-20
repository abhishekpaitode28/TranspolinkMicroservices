
namespace TranspoLink.Modules.Compliance.Application.DTOs
{
	public class ComplianceRecordDto
	{
		public Guid Id { get; set; }
		public Guid EntityId { get; set; }
		public string? Type { get; set; }
		public string? Result { get; set; }
		public string? Notes { get; set; } = string.Empty;

		// ── Enriched from Incident service (when Type = "Incident") ───────────
		public string IncidentType { get; set; } = "Unknown";
		public string IncidentLocation { get; set; } = "Unknown";
		public string IncidentStatus { get; set; } = "Unknown";

		// ── Enriched from Transport service (when Type = "Transport") ─────────
		public string? RouteType { get; set; } = "Unknown";
		public string? RouteStartPoint { get; set; } = "Unknown";
		public string? RouteEndPoint { get; set; } = "Unknown";
		public string? RouteStatus { get; set; } = "Unknown";
	}
}
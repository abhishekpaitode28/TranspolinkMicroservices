using TranspoLink.Modules.Compliance.Application.DTOs;

namespace TranspoLink.Modules.Compliance.Application.Services
{
	public interface IComplianceRecordService
	{
		// Creates a specific pass/fail record linked to an Audit
		Task<ComplianceRecordResponseDto> CreateRecordAsync(NewComplianceRecordRequest request);

		// Retrieves all individual records for a specific Audit session
		Task<List<ComplianceRecordResponseDto>> GetRecordsByAuditAsync(Guid auditId);

		// Deletes a specific record by its unique ID
		Task<bool> DeleteRecordAsync(Guid id);
	}
}
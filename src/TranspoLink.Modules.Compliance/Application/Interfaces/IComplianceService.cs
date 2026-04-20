using TranspoLink.Modules.Compliance.Application.DTOs;

public interface IComplianceService
{
	Task<List<AuditDto>> GetAllAuditsAsync();
	Task<AuditDto> CreateAuditAsync(CreateAuditRequest request);
	Task <AuditDto?>GetAuditsAsync(Guid id);
	Task<AuditDto?> UpdateAuditAsync(Guid id, UpdateAuditRequest request);
}
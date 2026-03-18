using TranspoLink.Modules.Compliance.Entities;

namespace TranspoLink.Modules.Compliance.Infrastructure.Repositories
{
	public interface IComplianceRecordRepository
	{
		Task<List<ComplianceRecord>> GetByAuditIdAsync(Guid auditId);
		Task<ComplianceRecord?> GetByIdAsync(Guid id);
		Task AddAsync(ComplianceRecord entity);
		void Delete(ComplianceRecord entity);
		Task SaveChangesAsync();
	}
}
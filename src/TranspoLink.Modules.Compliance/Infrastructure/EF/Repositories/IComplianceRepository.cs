using TranspoLink.Modules.Compliance.Entities;

public interface IComplianceRepository
{
	Task<List<Audit>> GetAllWithRecordsAsync();
	Task<Audit?> GetByIdWithRecordsAsync(Guid id);
	Task AddAsync(Audit audit);
	Task<Audit?> GetByIdAsync(Guid id);
	void Update(Audit audit);
	Task SaveAsync();
}
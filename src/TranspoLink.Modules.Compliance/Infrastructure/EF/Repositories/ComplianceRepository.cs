using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Compliance.Entities;
using TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data;

public class ComplianceRepository : IComplianceRepository
{
	private readonly ComplianceDbContext _context;

	public ComplianceRepository(IDbContextFactory<ComplianceDbContext> context)
	{
		_context = context.CreateDbContext();
	}

	public async Task<List<Audit>> GetAllWithRecordsAsync()
	{
		// Using the relationship defined in your entity (virtual ICollection)
		return await _context.Audits
			.Include(a => a.ComplianceRecords)
			.ToListAsync();
	}

	public async Task<Audit?> GetByIdAsync(Guid id)
	{
		return await _context.Audits.FindAsync(id);
	}

	public void Update(Audit audit)
	{
		_context.Audits.Update(audit);
	}
	public async Task<Audit?> GetByIdWithRecordsAsync(Guid id)
	{
		return await _context.Audits
			.Include(a => a.ComplianceRecords)
			.FirstOrDefaultAsync(a => a.Id == id);
	}

	public async Task AddAsync(Audit audit) => await _context.Audits.AddAsync(audit);

	public async Task SaveAsync() => await _context.SaveChangesAsync();

	public void Dispose()
	{
		_context?.Dispose();
	}
}

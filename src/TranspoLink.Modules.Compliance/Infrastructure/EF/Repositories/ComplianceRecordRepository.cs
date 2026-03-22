using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Compliance.Entities;
using TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data;

namespace TranspoLink.Modules.Compliance.Infrastructure.Repositories
{
    public class ComplianceRecordRepository : IComplianceRecordRepository
    {
        private readonly ComplianceDbContext _context;

        public ComplianceRecordRepository(IDbContextFactory<ComplianceDbContext> context)
        {
            _context = context.CreateDbContext();
        }

        public async Task<List<ComplianceRecord>> GetByAuditIdAsync(Guid auditId)
        {
            // Uses the relationship to find records belonging to a specific Audit
            return await _context.ComplianceRecords
                .Where(r => r.AuditId == auditId)
                .ToListAsync();
        }

        public async Task<ComplianceRecord?> GetByIdAsync(Guid id)
        {
            return await _context.ComplianceRecords.FindAsync(id);
        }

        public async Task AddAsync(ComplianceRecord entity)
        {
            await _context.ComplianceRecords.AddAsync(entity);
        }

        public void Delete(ComplianceRecord entity)
        {
            _context.ComplianceRecords.Remove(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
		public void Dispose()
		{
			_context?.Dispose();
		}
	}
}
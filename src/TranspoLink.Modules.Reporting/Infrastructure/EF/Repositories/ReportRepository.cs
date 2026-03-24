using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Reporting.Application.Interfaces;
using TranspoLink.Modules.Reporting.Domain.Entities;

namespace TranspoLink.Modules.Reporting.Infrastructure.EF.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ReportingDbContext _context;
        public ReportRepository(ReportingDbContext context) => _context = context;

        public async Task AddAsync(Report report)
        {
            await _context.Reports.AddAsync(report);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Report>> GetAllAsync() => await _context.Reports.ToListAsync();

        // FIX: Implement missing members
        public async Task<Report?> GetByIdAsync(Guid id) => await _context.Reports.FindAsync(id);

        public async Task<IEnumerable<Report>> GetByScopeAsync(string scope)
            => await _context.Reports.Where(r => r.Scope == scope).ToListAsync();

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
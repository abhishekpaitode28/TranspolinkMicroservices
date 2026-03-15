//// GetByScope, GetLatest, GetByDateRange
//// TODO: Implement
//using Microsoft.EntityFrameworkCore;
//using TranspoLink.Modules.Reporting.Domain.Entities;
//using TranspoLink.Modules.Reporting.Application.Interfaces;

//using TranspoLink.SharedKernel.Infrastructure.Repositories;

//namespace TranspoLink.Modules.Reporting.Infrastructure.EF.Repositories;

//public class ReportRepository : Repository<Report, ReportingDbContext>, IReportRepository
//{
//    public ReportRepository(ReportingDbContext context) : base(context) { }

//    public async Task<IEnumerable<Report>> GetReportsByScopeAsync(string scope)
//    {
//        return await _dbSet
//            .Where(r => r.Scope == scope)
//            .OrderByDescending(r => r.GeneratedDate)
//            .ToListAsync();
//    }
//}

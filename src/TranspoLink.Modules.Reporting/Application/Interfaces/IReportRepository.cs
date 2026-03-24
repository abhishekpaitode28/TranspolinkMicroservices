using TranspoLink.Modules.Reporting.Domain.Entities;

namespace TranspoLink.Modules.Reporting.Application.Interfaces
{
    public interface IReportRepository
    {
        Task<Report?> GetByIdAsync(Guid id);
        Task<IEnumerable<Report>> GetAllAsync();
        Task AddAsync(Report report);
        Task SaveChangesAsync();
    }
}
using System.Linq.Expressions;
using TranspoLink.SharedKernel.Entities;

public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id);           // match implementation
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate); // add
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);               // match implementation
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);   // add
    IQueryable<T> Query();                    // add
    Task<int> SaveChangesAsync();
}
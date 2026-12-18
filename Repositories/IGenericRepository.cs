using System.Linq.Expressions;
using ClinicManagement.Api.Entities;

namespace ClinicManagement.Api.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct, params Expression<Func<T, object>>[] includes);
    Task<T?> GetByIdAsync(int id, CancellationToken ct, params Expression<Func<T, object>>[] includes);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct);
    Task AddAsync(T entity, CancellationToken ct);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync(CancellationToken ct);
}

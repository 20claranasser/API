using System.Linq.Expressions;
using ClinicManagement.Api.Data;
using ClinicManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Repositories;

// The only class that talks to the DbContext.
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly ClinicDbContext _context;
    private readonly DbSet<T> _set;

    public GenericRepository(ClinicDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set.AsNoTracking();
        foreach (var include in includes) query = query.Include(include);
        return await query.ToListAsync(ct);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _set;
        foreach (var include in includes) query = query.Include(include);
        return await query.FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct) =>
        _set.AnyAsync(predicate, ct);

    public async Task AddAsync(T entity, CancellationToken ct) =>
        await _set.AddAsync(entity, ct);

    public void Update(T entity) => _set.Update(entity);

    public void Delete(T entity) => _set.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);
}

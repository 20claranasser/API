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

    public async Task<IEnumerable<T>> GetAllAsync() =>
        await _set.AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(int id) =>
        await _set.FindAsync(id);

    public async Task AddAsync(T entity) =>
        await _set.AddAsync(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Delete(T entity) => _set.Remove(entity);

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}

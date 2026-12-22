using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Repositories.Classes;

public class DoctorRepository : GenericRepository<Doctor, int>, IDoctorRepository
{
    private readonly ClinicDbContext _dbContext;

    public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
    {
        return await _dbContext.Doctors
            .AsNoTracking()
            .Include(d => d.Clinic)
            .ToListAsync(ct);
    }

    public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
    {
        return await _dbContext.Doctors
            .Include(d => d.Clinic)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }
}

using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentDto>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
    Task<AppointmentDto?> GetByIdWithDetatilsAsync(int id, CancellationToken ct = default);
    Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default);
    Task<bool> CancelAsync(int id, CancellationToken ct = default);
    Task<bool> CompleteAsync(int id, CancellationToken ct = default);


}

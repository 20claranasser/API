using AutoMapper;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes;

public class DoctorService(
    IDoctorRepository doctorRepository,
    IAppointmentRepository appointmentRepository,
    IMapper mapper
    ) : IDoctorService
{
    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var doctors = await doctorRepository.GetAllWithClinicAsync(ct);
        return mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        return mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        // TODO: Check Email and Phone


        var doctor = mapper.Map<Doctor>(dto);
        await doctorRepository.AddAsync(doctor, ct);
        return mapper.Map<DoctorDto>(doctor);
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        if (doctor is null) return false;

        // TODO: Check Email and Phone

        mapper.Map(dto, doctor);
        return await doctorRepository.UpdateAsync(doctor, ct) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        if (doctor is null) return false;

        // Upcoming = still Scheduled and not finished yet
        if (await appointmentRepository.AnyAsync(A => A.DoctorId == id
                                                   && A.Status == AppointmentStatus.Scheduled
                                                   && A.EndTime > DateTime.Now, ct))
            throw new ConflictException($"Doctor {id} has upcoming appointments and can't be removed.");

        // Old appointments are kept as history and still point to the doctor (Restrict foreign key),
        // so without this check the database would refuse the delete and the client would get a 500
        if (await appointmentRepository.AnyAsync(A => A.DoctorId == id, ct))
            throw new ConflictException($"Doctor {id} has appointment history and can't be removed.");

        return await doctorRepository.DeleteAsync(doctor, ct) > 0;
    }
}

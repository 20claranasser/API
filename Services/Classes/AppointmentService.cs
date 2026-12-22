using AutoMapper;
using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Repositories.Classes;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes;

public class AppointmentService(
    IAppointmentRepository appointmentRepository,
    IDoctorRepository doctorRepository,
    IGenericRepository<Patient, int> patientRepository,
    IMapper mapper
    ) : IAppointmentService
{
    public async Task<IEnumerable<AppointmentDto>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
    {
        var appointments = await appointmentRepository.SearchAsync(doctorId, date, ct);
        return mapper.Map<IEnumerable<AppointmentDto>>(appointments);
    }
    public async Task<AppointmentDto?> GetByIdWithDetatilsAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointmentRepository.GetByIdWithDetailsAsync(id, ct);

        if (appointment is null) throw new NotFoundException($"Appointment with id:{id} not found");

        return mapper.Map<AppointmentDto>(appointment);
    }
    public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(dto.DoctorId, ct);
        if (doctor is null) throw new BadRequestException($"Doctor {dto.DoctorId} not exist.");

        if (!doctor.Clinic.IsActive)
            throw new ConflictException($"Clinic {doctor.Clinic.Name} is inactive and can't take new bookings");

        if (!await patientRepository.AnyAsync(P => P.Id == dto.PatientId, ct))
            throw new BadRequestException($"Patient {dto.PatientId} not exist.");


        var end = dto.StartTime.AddMinutes(dto.DurationMinutes);
        if (await appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))
            throw new ConflictException($"Doctor already has an appointments at this time");

        // A patient can't be in two places at once, even with two different doctors
        if (await appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct))
            throw new ConflictException("Patient already has an appointment at this time");


        var appointment = mapper.Map<Appointment>(dto);

        await appointmentRepository.AddAsync(appointment);

        return mapper.Map<AppointmentDto>(await appointmentRepository.GetByIdWithDetailsAsync(appointment.Id, ct));
    }
    public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointmentRepository.GetByIdAsync(id, ct);
        if (appointment is null) throw new NotFoundException($"Appointment with id:{id} not found");

        if (appointment.Status != AppointmentStatus.Scheduled)
            throw new ConflictException($"The Appointment is already {appointment.Status} and can't be cancelled.");

        if (appointment.StartTime <= DateTime.Now)
            throw new ConflictException($"The Appointment is already started and can't be cancelled.");


        appointment.Status = AppointmentStatus.Cancelled;

        await appointmentRepository.UpdateAsync(appointment, ct);
        return true;

    }
    public async Task<bool> CompleteAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointmentRepository.GetByIdAsync(id, ct);
        if (appointment is null) throw new NotFoundException($"Appointment with id:{id} not found");

        if (appointment.Status != AppointmentStatus.Scheduled)
            throw new ConflictException($"The Appointment is already {appointment.Status} and can't be completed.");

        if (appointment.StartTime > DateTime.Now)
            throw new ConflictException("The Appointment has not started yet and can't be completed.");

        appointment.Status = AppointmentStatus.Completed;

        await appointmentRepository.UpdateAsync(appointment, ct);
        return true;
    }


}

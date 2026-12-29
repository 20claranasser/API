using AutoMapper;
using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Entities.Enums;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Jobs;
using ClinicManagementSystem.Repositories.Classes;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;
using Hangfire;
using System.Diagnostics.CodeAnalysis;

namespace ClinicManagementSystem.Services.Classes;

public class AppointmentService(
    IAppointmentRepository appointmentRepository,
    IDoctorRepository doctorRepository,
    IGenericRepository<Patient, int> patientRepository,
    IHolidayService holidayService,
    IBackgroundJobClient backgroundJobClient,
    IMapper mapper,
    ILogger<AppointmentService> logger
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

        if (!await patientRepository.AnyAsync(P => P.Id == dto.PatientId, ct))
            throw new BadRequestException($"Patient {dto.PatientId} not exist.");

        if (!doctor.Clinic.IsActive)
            Reject($"Clinic {doctor.Clinic.Name} is inactive and can't take new bookings", dto);

        if (await holidayService.IsPublicHolidayAsync(DateOnly.FromDateTime(dto.StartTime), ct))
            Reject("The clinic is closed on public holidays.", dto);

        var end = dto.StartTime.AddMinutes(dto.DurationMinutes);
        if (await appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))
            Reject("Doctor already has an appointments at this time", dto);

        // A patient can't be in two places at once, even with two different doctors
        if (await appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct))
            Reject("Patient already has an appointment at this time", dto);


        var appointment = mapper.Map<Appointment>(dto);

        await appointmentRepository.AddAsync(appointment);

        logger.LogInformation("Appointment {AppointmentId} booked for patient {PatientId} with doctor {DoctorId} at {StartTime}",
            appointment.Id, dto.PatientId, dto.DoctorId, dto.StartTime);

        QueueConfirmationEmail(appointment.Id);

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

        logger.LogInformation("Appointment {AppointmentId} cancelled", id);
        return true;

    }
    public async Task<bool> CompleteAsync(int id, CancellationToken ct = default)
    {
        var appointment = await appointmentRepository.GetByIdAsync(id, ct);
        if (appointment is null) throw new NotFoundException($"Appointment with id:{id} not found");

        if (appointment.Status != AppointmentStatus.Scheduled)
            RejectCompletion(id, $"The Appointment is already {appointment.Status} and can't be completed.");

        if (appointment.StartTime > DateTime.Now)
            RejectCompletion(id, "The Appointment has not started yet and can't be completed.");

        appointment.Status = AppointmentStatus.Completed;

        await appointmentRepository.UpdateAsync(appointment, ct);

        logger.LogInformation("Appointment {AppointmentId} completed", id);
        return true;
    }

    // Only saves the job, Hangfire sends the email later. The appointment is already booked here,
    // so a failure to save the job is logged and the client still gets 201
    private void QueueConfirmationEmail(int appointmentId)
    {
        try
        {
            backgroundJobClient.Enqueue<AppointmentEmailJobs>(J => J.SendConfirmationAsync(appointmentId, CancellationToken.None));
        }
        catch (BackgroundJobClientException ex)
        {
            logger.LogError(ex, "Could not queue the confirmation email for appointment {AppointmentId}", appointmentId);
        }
    }

    // Every rejected booking leaves a Warning in the log, then the client gets 409
    [DoesNotReturn]
    private void Reject(string reason, CreateAppointmentDto dto)
    {
        logger.LogWarning("Booking rejected for patient {PatientId} with doctor {DoctorId} at {StartTime}: {Reason}",
            dto.PatientId, dto.DoctorId, dto.StartTime, reason);
        throw new ConflictException(reason);
    }

    [DoesNotReturn]
    private void RejectCompletion(int id, string reason)
    {
        logger.LogWarning("Completing appointment {AppointmentId} refused: {Reason}", id, reason);
        throw new ConflictException(reason);
    }
}

using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers;

public class AppointmentsController(
    IAppointmentService appointmentService,
    IValidator<CreateAppointmentDto> createValidator
    ) : ApiBaseController
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll(int? doctorId, DateOnly? date, CancellationToken ct = default)
    {
        var appointments = await appointmentService.SearchAsync(doctorId, date, ct);
        return Ok(appointments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> Get(int id, CancellationToken ct = default)
    {
        var appointment = await appointmentService.GetByIdWithDetatilsAsync(id, ct);
        return Ok(appointment);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto, CancellationToken ct = default)
    {
        // TODO: Check Dto
        var result = await createValidator.ValidateAsync(dto, ct);
        if (!result.IsValid) return ValidationProblem(ToModelStatus(result));


        var appointment = await appointmentService.CreateAsync(dto, ct);
        return CreatedAtAction("Get", new { id = appointment.Id }, appointment);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
    {
        return await appointmentService.CancelAsync(id, ct) ? NoContent() : NotFound();
    }

    [HttpPost("{id:int}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Complete(int id, CancellationToken ct = default)
    {
        return await appointmentService.CompleteAsync(id, ct) ? NoContent() : NotFound();
    }

}

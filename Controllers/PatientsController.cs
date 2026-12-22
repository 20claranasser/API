using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.DTOs.Patients;
using ClinicManagementSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers;


public class PatientsController(
    IPatientService patientService,
    IValidator<CreatePatientDto> createValidator,
    IValidator<UpdatePatientDto> updateValidator
    ) : ApiBaseController
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct = default)
    {
        var result = await patientService.GetAllAsync(ct);
        return Ok(result);
    }



    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PatientDto>> Get(int id, CancellationToken ct = default)
    {
        var result = await patientService.GetByIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }


    [HttpGet("{id:int}/appointments")] // GET: /api/patients/5/appointments --> Patient history
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments(int id, CancellationToken ct = default)
    {
        var result = await patientService.GetAppointmentsAsync(id, ct);
        return Ok(result);
    }


    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct = default)
    {
        var res = await createValidator.ValidateAsync(dto, ct);

        if (!res.IsValid) return ValidationProblem(ToModelStatus(res));

        var result = await patientService.CreateAsync(dto, ct);
        return CreatedAtAction("Get", new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdatePatientDto dto, CancellationToken ct = default)
    {
        var res = await updateValidator.ValidateAsync(dto, ct);

        if (!res.IsValid) return ValidationProblem(ToModelStatus(res));

        var result = await patientService.UpdateAsync(id, dto, ct);
        return result ? NoContent() : NotFound();
    }


    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var result = await patientService.DeleteAsync(id, ct);
        return result ? NoContent() : NotFound();
    }


}

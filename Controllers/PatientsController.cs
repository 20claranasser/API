using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers;

// The controller only knows IPatientService — never the repository or the DbContext.
// No PATCH here: a patient has no on/off status like a clinic's IsActive.
[ApiController]
[Route("api/[controller]")]   // → api/patients
public class PatientsController : ControllerBase
{
    private readonly IPatientService _service;

    public PatientsController(IPatientService service) => _service = service;

    // GET api/patients → 200 + list (empty list is still 200)
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    // GET api/patients/2 → 200 / 404
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
    {
        var patient = await _service.GetByIdAsync(id, ct);
        if (patient is null) return NotFound();
        return Ok(patient);
    }

    // POST api/patients → 201 + Location + patient. Bad body → 400 (automatic). Same phone → 409.
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/patients/5 → 204 / 404
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, UpdatePatientDto dto, CancellationToken ct)
    {
        if (!await _service.UpdateAsync(id, dto, ct)) return NotFound();
        return NoContent();
    }

    // DELETE api/patients/5 → 204 / 404
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!await _service.DeleteAsync(id, ct)) return NotFound();
        return NoContent();
    }
}

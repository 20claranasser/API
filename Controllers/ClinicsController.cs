using ClinicManagement.Api.DTOs;
using ClinicManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]   // → api/clinics
public class ClinicsController : ControllerBase
{
    // The controller only knows IClinicService — never the repository or the DbContext.
    private readonly IClinicService _service;

    public ClinicsController(IClinicService service) => _service = service;

    // GET api/clinics → 200 + list
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll()
    {
        var clinics = await _service.GetAllAsync();
        return Ok(clinics);
    }

    // GET api/clinics/5 → 200 / 404.  "abc" never matches {id:int} → 404.
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClinicDto>> GetById(int id)
    {
        var clinic = await _service.GetByIdAsync(id);
        if (clinic is null) return NotFound();
        return Ok(clinic);
    }

    // POST api/clinics → 201 + Location header + clinic.  Bad body → 400 (automatic).
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/clinics/5 → 204 / 404
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateClinicDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound();
        return NoContent();
    }

    // PATCH api/clinics/5/status → 204 / 404
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus(int id, ClinicStatusDto dto)
    {
        var changed = await _service.SetStatusAsync(id, dto.IsActive!.Value);
        if (!changed) return NotFound();
        return NoContent();
    }

    // DELETE api/clinics/5 → 204 / 404
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}

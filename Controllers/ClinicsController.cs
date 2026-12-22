using ClinicManagementSystem.DTOs.Clinics;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ClinicsController(IClinicService clinicService) : ControllerBase
{
    [HttpGet] // GET: /api/clinics --> Get all clinics
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct = default)
    {
        var result = await clinicService.GetAllAsync(ct);
        return Ok(result); // 200 Ok
    }


    [HttpGet("{id:int}")] // GET: /api/clinics/5 --> Get clinic By Id
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct = default)
    {
        var result = await clinicService.GetByIdAsync(id, ct);
        if (result is null) return NotFound(); // 404
        return Ok(result); // 200 OK
    }


    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct = default)
    {
        var result = await clinicService.CreateAsync(dto, ct);
        return CreatedAtAction("GetById", new { id = result.Id }, result); // 201
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct = default)
    {
        var result = await clinicService.UpdateAsync(id, dto, ct);
        return result ? NoContent() : NotFound();
    }


    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var result = await clinicService.DeleteAsync(id, ct);
        return result ? NoContent() : NotFound();
    }


    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
    {
        var result = await clinicService.ChangeStatusAsync(id, dto, ct);
        return result ? NoContent() : NotFound();
    }

}

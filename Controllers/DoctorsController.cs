using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers;


[ApiController]
[Route("api/[controller]")]
public class DoctorsController(IDoctorService doctorService) : ControllerBase
{


    [HttpGet] // GET: /api/doctors --> Get all doctors
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct = default)
    {
        var result = await doctorService.GetAllAsync(ct);
        return Ok(result); // 200 Ok
    }


    [HttpGet("{id:int}")] // GET: /api/doctors/5 --> Get doctor By Id
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct = default)
    {
        var result = await doctorService.GetByIdAsync(id, ct);
        if (result is null) return NotFound(); // 404
        return Ok(result); // 200 OK
    }


    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct = default)
    {
        var result = await doctorService.CreateAsync(dto, ct);
        return CreatedAtAction("GetById", new { id = result.Id }, result); // 201
    }


    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var result = await doctorService.UpdateAsync(id, dto, ct);
        return result ? NoContent() : NotFound();
    }


    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var result = await doctorService.DeleteAsync(id, ct);
        return result ? NoContent() : NotFound();
    }

}

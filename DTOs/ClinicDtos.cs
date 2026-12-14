using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.Api.DTOs;

// Response — what the client reads.
public class ClinicDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public bool IsActive { get; set; }
}

// Request (POST) — no Id, no CreatedAt, so "id": 50 in the body is simply ignored.
public class CreateClinicDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = null!;

    [Required, StringLength(100)]
    public string Specialty { get; set; } = null!;

    [Required, StringLength(150)]
    public string Location { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;
}

// Request (PUT) — the Id comes from the route.
public class UpdateClinicDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = null!;

    [Required, StringLength(100)]
    public string Specialty { get; set; } = null!;

    [Required, StringLength(150)]
    public string Location { get; set; } = null!;

    [Required, StringLength(20)]
    public string Phone { get; set; } = null!;
}

// Request (PATCH /status) — changes one field only.
public class ClinicStatusDto
{
    [Required]
    public bool? IsActive { get; set; }
}

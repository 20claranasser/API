namespace ClinicManagementSystem.DTOs.Holidays;

// Only the fields we need from the holiday API response
public class PublicHolidayDto
{
    public DateOnly Date { get; set; }
    public string? Name { get; set; }
    public List<string>? HolidayTypes { get; set; }
}

namespace ClinicManagementSystem.Settings;

public class EmailSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Password { get; set; } // Empty with smtp4dev. A real one belongs in User Secrets, not in appsettings
    public bool UseStartTls { get; set; }
}

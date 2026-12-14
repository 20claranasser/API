using System.Text.Json;
using ClinicManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Data.Seed;

public static class DataSeeder
{
    // Applies pending migrations, then loads clinics.json once (only when the table is empty).
    public static async Task SeedAsync(ClinicDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Clinics.AnyAsync())
            return;

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", "clinics.json");
        if (!File.Exists(path))
            return;

        var json = await File.ReadAllTextAsync(path);
        var clinics = JsonSerializer.Deserialize<List<Clinic>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (clinics is { Count: > 0 })
        {
            await context.Clinics.AddRangeAsync(clinics);
            await context.SaveChangesAsync();
        }
    }
}

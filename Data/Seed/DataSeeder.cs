using System.Text.Json;
using System.Text.Json.Serialization;
using ClinicManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api.Data.Seed;

public static class DataSeeder
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }   // "Consultant", "Female" → enums
    };

    // Applies pending migrations, then loads each JSON file once (only when its table is empty).
    // Order matters: doctors point to clinics by clinicId.
    public static async Task SeedAsync(ClinicDbContext context)
    {
        await context.Database.MigrateAsync();

        await SeedTableAsync(context, context.Clinics, "clinics.json");
        await SeedTableAsync(context, context.Doctors, "doctors.json");
        await SeedTableAsync(context, context.Patients, "patients.json");
    }

    private static async Task SeedTableAsync<T>(ClinicDbContext context, DbSet<T> set, string fileName)
        where T : BaseEntity
    {
        if (await set.AnyAsync()) return;

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData", fileName);
        if (!File.Exists(path)) return;

        var items = JsonSerializer.Deserialize<List<T>>(await File.ReadAllTextAsync(path), Options);
        if (items is not { Count: > 0 }) return;

        await set.AddRangeAsync(items);
        await context.SaveChangesAsync();
    }
}

using System.Text.Json.Serialization;
using ClinicManagement.Api.Data;
using ClinicManagement.Api.Data.Seed;
using ClinicManagement.Api.Handlers;
using ClinicManagement.Api.Repositories;
using ClinicManagement.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Services ----
builder.Services.AddControllers()
    .AddJsonOptions(o =>
        // Enums travel as text both ways: send "Female", read back "Female" (not 2)
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();

// Global error handling: one ProblemDetails shape for every error
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---- Migrate + seed clinics, doctors, patients on startup ----
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
    await DataSeeder.SeedAsync(context);
}

// ---- Pipeline ----
// First, so it wraps everything after it: middleware only catches what runs after it.
app.UseExceptionHandler();
app.UseStatusCodePages();   // bare 404/405 from routing also come back as ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

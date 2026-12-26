using ClinicManagementSystem;
using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Profiles;
using ClinicManagementSystem.Repositories.Classes;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Classes;
using ClinicManagementSystem.Services.Interfaces;
using ClinicManagementSystem.Settings;
using ClinicManagementSystem.Validators.Patients;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog replaces the built-in providers, levels and sinks come from the "Serilog" section in appsettings
builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

// Add services to the container.

builder.Services.AddControllers(); // Reigster Built-in Web Api Services
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();

builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// Holiday API: settings + typed HttpClient
builder.Services.Configure<HolidayApiSettings>(builder.Configuration.GetSection("HolidayApi"));

builder.Services.AddHttpClient<IHolidayService, HolidayService>((sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<HolidayApiSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddAutoMapper(config =>
{
    config.AddProfile(new MappingProfile());
});

builder.Services.AddDbContext<ClinicDbContext>(config =>
{
    config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


builder.Services.AddExceptionHandler<GlobalExceptionHander>().AddProblemDetails();

builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>(); // To Add All Validators

var app = builder.Build();

await app.MigrateAndSeedAsnyc();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

using ClinicManagementSystem;
using ClinicManagementSystem.BackgroundServices;
using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.HealthChecks;
using ClinicManagementSystem.Profiles;
using ClinicManagementSystem.Repositories.Classes;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Classes;
using ClinicManagementSystem.Services.Interfaces;
using ClinicManagementSystem.Settings;
using ClinicManagementSystem.Validators.Patients;
using FluentValidation;
using Hangfire;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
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

builder.Services.AddHttpClient<IHolidayService, HolidayService>(ConfigureHolidayClient);
builder.Services.AddHttpClient<HolidayApiHealthCheck>(ConfigureHolidayClient);

static void ConfigureHolidayClient(IServiceProvider sp, HttpClient client)
{
    var settings = sp.GetRequiredService<IOptions<HolidayApiSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(5);
}

builder.Services.AddAutoMapper(config =>
{
    config.AddProfile(new MappingProfile());
});

builder.Services.AddDbContext<ClinicDbContext>(config =>
{
    config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


// Hangfire: jobs are stored in SQL Server (schema HangFire), the server runs them inside this app
builder.Services.Configure<JobSettings>(builder.Configuration.GetSection("Jobs"));

builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

// Emails
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailService, EmailService>();

// The hand-made loop from the start of the session, only to compare it with Hangfire
if (builder.Environment.IsDevelopment())
    builder.Services.AddHostedService<TickWorker>();

// Health checks: the "ready" tag selects what /health/ready runs
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ClinicDbContext>("database", tags: ["ready"])
    .AddCheck<HolidayApiHealthCheck>("holiday-api", tags: ["ready"]);

builder.Services.AddExceptionHandler<GlobalExceptionHander>().AddProblemDetails();

builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>(); // To Add All Validators

var app = builder.Build();

await app.MigrateAndSeedAsnyc(); // Creates the database, so it must run before Hangfire uses it

app.ScheduleRecurringJobs();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseHangfireDashboard("/hangfire"); // Opens only from the same machine by default

app.MapControllers();

// Live: is the app running? Runs no checks, so a broken database doesn't cause a restart
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false,
    ResponseWriter = HealthResponseWriter.WriteAsync
});

// Ready: can it serve requests now? Healthy and Degraded give 200, Unhealthy gives 503
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = HealthResponseWriter.WriteAsync
});

app.Run();

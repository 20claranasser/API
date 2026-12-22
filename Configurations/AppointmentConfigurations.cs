using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations;

public class AppointmentConfigurations : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.Property(A => A.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(A => A.Patient)
            .WithMany(P => P.Appointments)
            .HasForeignKey(A => A.PatientId)
            .OnDelete(DeleteBehavior.Restrict);



        builder.HasOne(A => A.Doctor)
            .WithMany(D => D.Appointments)
            .HasForeignKey(A => A.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasIndex(A => new { A.DoctorId, A.StartTime });
    }
}

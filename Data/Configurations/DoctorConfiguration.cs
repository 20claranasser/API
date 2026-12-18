using ClinicManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Api.Data.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Email).IsRequired().HasMaxLength(100);
        builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);

        builder.Property(d => d.Title)
               .HasConversion<string>()      // saved as text: "Consultant"
               .HasMaxLength(20);

        builder.Property(d => d.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

        // A clinic with doctors can't be deleted (the service returns 409 before the DB refuses).
        builder.HasOne(d => d.Clinic)
               .WithMany(c => c.Doctors)
               .HasForeignKey(d => d.ClinicId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

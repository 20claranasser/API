using ClinicManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Api.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.Property(p => p.FullName).IsRequired().HasMaxLength(100);

        // Rule SC-3: two patients can't share a phone.
        builder.Property(p => p.Phone).IsRequired().HasMaxLength(20);
        builder.HasIndex(p => p.Phone).IsUnique();

        builder.Property(p => p.Email).HasMaxLength(100);   // optional
        builder.Property(p => p.DateOfBirth).IsRequired();  // DateOnly → SQL "date"

        builder.Property(p => p.Gender)
               .IsRequired()
               .HasConversion<string>()                     // saved as text: "Female"
               .HasMaxLength(10);

        builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
    }
}

using ClinicManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.Configurations;

public class ClinicConfigurations : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.Property(C => C.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(C => C.Name).IsUnique();
        builder.Property(C => C.Specialty).IsRequired().HasMaxLength(100);
        builder.Property(C => C.Location).IsRequired().HasMaxLength(200);
        builder.Property(C => C.Phone).IsRequired().HasMaxLength(20);

    }
}

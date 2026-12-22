using AutoMapper;
using ClinicManagementSystem.DTOs.Appointments;
using ClinicManagementSystem.DTOs.Clinics;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.DTOs.Patients;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapClinic();
        MapDoctor();
        MapPatient();
        MapAppointment();
    }

    private void MapPatient()
    {
        CreateMap<Patient, PatientDto>();
        CreateMap<CreatePatientDto, Patient>();
        CreateMap<UpdatePatientDto, Patient>();
    }

    private void MapDoctor()
    {
        CreateMap<Doctor, DoctorDto>()
            .ForMember(dest => dest.ClinicName,
                       opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : null));
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();
    }

    private void MapClinic()
    {
        CreateMap<Clinic, ClinicDto>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>();
    }

    private void MapAppointment()
    {
        CreateMap<Appointment, AppointmentDto>()
            .ForMember(d => d.ClinicName, opt => opt.MapFrom(s => s.Doctor.Clinic.Name))
            .ForMember(d => d.DoctorName, opt => opt.MapFrom(s => s.Doctor.FullName))
            .ForMember(d => d.PatientName, opt => opt.MapFrom(s => s.Patient.FullName))
            ;
        CreateMap<CreateAppointmentDto, Appointment>()
            .ForMember(d => d.EndTime, opt => opt.MapFrom(s => s.StartTime.AddMinutes(s.DurationMinutes)))
            ;
    }
}

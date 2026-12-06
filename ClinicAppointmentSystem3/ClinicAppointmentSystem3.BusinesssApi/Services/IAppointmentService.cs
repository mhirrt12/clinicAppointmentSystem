using ClinicAppointmentSystem3.BusinesssApi.DTOs.Appointments;
using ClinicAppointmentSystem3.Data.Entities;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> CreateAsync( int patientUserId, CreateAppointmentDto dto);

    Task<List<AppointmentResponseDto>> GetAllAsync();

    Task<List<AppointmentResponseDto>> GetForPatientAsync(int patientUserId);

    Task<List<AppointmentResponseDto>> GetForDoctorAsync(int doctorUserId);

    Task<bool> UpdateStatusAsync(int appointmentId, AppointmentStatus status);

    Task<bool> CancelByPatientAsync(int appointmentId, int patientUserId);
    Task<bool> CancelByStaffAsync(int appointmentId);
    Task<bool> RescheduleByPatientAsync( int appointmentId, int patientUserId,RescheduleAppointmentDto dto);

    Task<bool> RescheduleByStaffAsync(int appointmentId,RescheduleAppointmentDto dto);
}
using ClinicAppointmentSystem3.BusinesssApi.DTOs;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public interface IPatientService
{
    Task<List<PatientResponseDto>> GetAllAsync();
    Task<PatientResponseDto?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(int id, UpdatePatientDto dto);
    Task<bool> DeleteAsync(int id);
}

using ClinicAppointmentSystem3.BusinesssApi.DTOs;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public interface IDoctorService
{
    Task<List<DoctorResponseDto>> GetAllAsync();
    Task<DoctorResponseDto?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(int id, UpdateDoctorDto dto);
    Task<bool> DeleteAsync(int id);
}


using ClinicAppointmentSystem3.BusinesssApi.DTOs;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public interface IUserService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> CreateDoctorAsync(CreateDoctorDto dto);
}

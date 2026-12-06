
using ClinicAppointmentSystem3.Data.Entities;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}

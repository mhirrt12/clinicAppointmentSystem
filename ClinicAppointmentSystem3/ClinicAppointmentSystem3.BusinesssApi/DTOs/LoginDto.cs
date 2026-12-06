using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentSystem3.BusinesssApi.DTOs;

public class LoginDto
{
    [Required]
    public string Username { get; set; } = "";
    [Required]
    public string Password { get; set; } = "";
}
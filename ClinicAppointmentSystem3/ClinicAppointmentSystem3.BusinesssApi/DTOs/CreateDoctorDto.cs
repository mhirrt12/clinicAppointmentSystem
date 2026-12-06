
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentSystem3.BusinesssApi.DTOs;

public class CreateDoctorDto
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = "";
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = "";
    [Required]
    [MinLength(8)]
    public string Password { get; set; } = "";
    [Required]
    [StringLength(100)]
    public string Specialization { get; set; } = "";
    [Required]
    public string Gender { get; set; } = "";
    [Required]
    [Phone]
    public string Phone { get; set; } = "";
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";
}

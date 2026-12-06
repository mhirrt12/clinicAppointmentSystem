using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentSystem3.BusinesssApi.DTOs;

public class UpdatePatientDto
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    [Range(1, 120)]
    public int Age { get; set; }

    [Required]
    public string Gender { get; set; } = "";

    [Required]
    [Phone]
    public string Phone { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";
}
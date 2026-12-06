using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentSystem3.BusinesssApi.DTOs.Appointments;

public class CreateAppointmentDto
{
    [Required]
    public int DoctorUserId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Reason { get; set; } = "";
}
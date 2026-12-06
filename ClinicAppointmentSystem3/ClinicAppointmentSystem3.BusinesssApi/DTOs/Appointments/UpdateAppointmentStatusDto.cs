using System.ComponentModel.DataAnnotations;
using ClinicAppointmentSystem3.Data.Entities;

namespace ClinicAppointmentSystem3.BusinesssApi.DTOs.Appointments;

public class UpdateAppointmentStatusDto
{
    [Required]
    public AppointmentStatus Status { get; set; }
}
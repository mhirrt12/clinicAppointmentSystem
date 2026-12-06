using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentSystem3.BusinesssApi.DTOs.Appointments;

public class RescheduleAppointmentDto
{
    [Required]
    public DateTime AppointmentDate { get; set; }
}
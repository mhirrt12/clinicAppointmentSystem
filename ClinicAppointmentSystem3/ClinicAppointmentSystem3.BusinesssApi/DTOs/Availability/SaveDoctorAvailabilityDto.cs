using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentSystem3.BusinesssApi.DTOs.Availability;

public class SaveDoctorAvailabilityDto
{
    [Required]
    public DayOfWeek Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;
}
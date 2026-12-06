
namespace ClinicAppointmentSystem3.Data.Entities;

public class DoctorAvailability
{
    public int Id { get; set; }
    public int DoctorUserId { get; set; }
    public DayOfWeek Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;
    public Doctor Doctor { get; set; } = null!;
}

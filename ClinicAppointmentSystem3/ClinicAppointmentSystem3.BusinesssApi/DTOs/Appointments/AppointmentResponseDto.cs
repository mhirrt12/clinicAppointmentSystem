namespace ClinicAppointmentSystem3.BusinesssApi.DTOs.Appointments;

public class AppointmentResponseDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = "";
    public int DoctorUserId { get; set; }
    public string DoctorName { get; set; } = "";
    public DateTime AppointmentDate { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "";
}
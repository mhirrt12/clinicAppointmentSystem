
namespace ClinicAppointmentSystem3.Data.Entities;

public class Doctor
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Specialization { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Gender { get; set; } = "";
    public User User { get; set; } = null!;
}

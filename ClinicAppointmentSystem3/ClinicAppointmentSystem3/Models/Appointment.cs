
using System;

namespace ClinicAppointmentSystem3.Models
{
    public enum AppointmentStatus
    { 
        Pending,Approved,Rejected,Completed,Cancelled

    }

    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = "";
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; } = "";
        public AppointmentStatus Status { get; set; }
    }
}


using ClinicAppointmentSystem3.BusinesssApi.DTOs.Appointments;
using ClinicAppointmentSystem3.Data.Context;
using ClinicAppointmentSystem3.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _context;
    private static readonly TimeSpan AppointmentDuration = TimeSpan.FromMinutes(30);

    public AppointmentService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<bool> RescheduleByPatientAsync( int appointmentId, int patientUserId, RescheduleAppointmentDto dto)
    {
        var appointment = await _context.Appointments.Include(a => a.Patient).FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        if (appointment.Patient.UserId != patientUserId)
            throw new UnauthorizedAccessException(
                "You cannot reschedule another patient's appointment.");

        return await RescheduleAsync(appointment, dto);
    }

    public async Task<bool> RescheduleByStaffAsync( int appointmentId, RescheduleAppointmentDto dto)
    {
        var appointment = await _context.Appointments .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        return await RescheduleAsync(appointment, dto);
    }
    private async Task<bool> RescheduleAsync( Appointment appointment,RescheduleAppointmentDto dto)
    {
        if (appointment.Status != AppointmentStatus.Pending && appointment.Status != AppointmentStatus.Approved)
        {
            throw new InvalidOperationException("Only pending or approved appointments can be rescheduled.");
        }
        DateTime newStart = dto.AppointmentDate;
        DateTime newEnd = newStart.AddMinutes(30);

        if (newStart <= DateTime.Now)
            throw new InvalidOperationException("Appointment date must be in the future.");

        bool doctorAvailable = await _context.DoctorAvailabilities.AnyAsync(a => a.DoctorUserId == appointment.DoctorUserId && a.Day == newStart.DayOfWeek &&
                a.IsAvailable && a.StartTime <= newStart.TimeOfDay && a.EndTime >= newEnd.TimeOfDay);

        if (!doctorAvailable)
            throw new InvalidOperationException("The doctor is not available at the selected date and time.");
        bool overlapping = await _context.Appointments.AnyAsync(a => a.Id != appointment.Id && a.DoctorUserId == appointment.DoctorUserId &&
                (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved) && a.AppointmentDate < newEnd && a.AppointmentDate.AddMinutes(30) > newStart);

        if (overlapping)
            throw new InvalidOperationException("The doctor already has another appointment during this time.");

        appointment.AppointmentDate = newStart;
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<AppointmentResponseDto> CreateAsync( int patientUserId, CreateAppointmentDto dto)
    {
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == patientUserId);

        if (patient == null)
            throw new InvalidOperationException("Patient profile not found.");

        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == dto.DoctorUserId);

        if (doctor == null)
            throw new InvalidOperationException("Doctor not found.");

        var appointmentStart = dto.AppointmentDate;
        var appointmentEnd = appointmentStart.Add(AppointmentDuration);

        if (appointmentStart <= DateTime.Now)
            throw new InvalidOperationException("Appointment date must be in the future.");

        var appointmentDay = appointmentStart.DayOfWeek;
        var appointmentTime = appointmentStart.TimeOfDay;
        var doctorAvailable = await _context.DoctorAvailabilities.AnyAsync(a =>
                a.DoctorUserId == dto.DoctorUserId && a.Day == appointmentDay && a.IsAvailable && a.StartTime <= appointmentTime && a.EndTime >= appointmentEnd.TimeOfDay);

        if (!doctorAvailable)
            throw new InvalidOperationException("The doctor is not available at the selected date and time.");

        var overlappingAppointment = await _context.Appointments.AnyAsync(a =>
                a.DoctorUserId == dto.DoctorUserId && (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved) &&a.AppointmentDate < appointmentEnd &&
                a.AppointmentDate.AddMinutes(30) > appointmentStart);

        if (overlappingAppointment)
            throw new InvalidOperationException("This doctor already has an appointment during the selected time.");

        var appointment = new Appointment {
            PatientId = patient.Id,
            DoctorUserId = doctor.UserId,
            AppointmentDate = appointmentStart,
            Reason = dto.Reason.Trim(),
            Status = AppointmentStatus.Pending
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return await GetResponseAsync(appointment.Id);
    }

    public async Task<List<AppointmentResponseDto>> GetAllAsync()
    {
        var appointments = await _context.Appointments.AsNoTracking().Include(a => a.Patient).ThenInclude(p => p.User).Include(a => a.Doctor).ThenInclude(d => d.User).OrderBy(a => a.AppointmentDate) .ToListAsync();

        return appointments.Select(MapToDto).ToList();
    }
    public async Task<List<AppointmentResponseDto>> GetForPatientAsync( int patientUserId)
    {
        var appointments = await _context.Appointments.AsNoTracking().Include(a => a.Patient).ThenInclude(p => p.User).Include(a => a.Doctor).ThenInclude(d => d.User)
            .Where(a => a.Patient.UserId == patientUserId).OrderBy(a => a.AppointmentDate) .ToListAsync();

        return appointments.Select(MapToDto).ToList();
    }
    public async Task<List<AppointmentResponseDto>> GetForDoctorAsync( int doctorUserId)
    {
        var appointments = await _context.Appointments.AsNoTracking().Include(a => a.Patient).ThenInclude(p => p.User).Include(a => a.Doctor).ThenInclude(d => d.User)
            .Where(a => a.DoctorUserId == doctorUserId).OrderBy(a => a.AppointmentDate) .ToListAsync();

        return appointments.Select(MapToDto).ToList();
    }
    public async Task<bool> UpdateStatusAsync( int appointmentId,AppointmentStatus status)
    {
        var appointment = await _context.Appointments .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        bool validTransition = appointment.Status switch
        {
            AppointmentStatus.Pending =>status == AppointmentStatus.Approved ||status == AppointmentStatus.Rejected,

            AppointmentStatus.Approved =>status == AppointmentStatus.Completed,_ => false
        };

        if (!validTransition)
            throw new InvalidOperationException( $"Cannot change appointment from {appointment.Status} to {status}.");

        appointment.Status = status;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CancelByPatientAsync(int appointmentId, int patientUserId)
    {
        var appointment = await _context.Appointments.Include(a => a.Patient).FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        if (appointment.Patient.UserId != patientUserId)
            throw new UnauthorizedAccessException("You cannot cancel another patient's appointment.");

        if (appointment.Status != AppointmentStatus.Pending)
            throw new InvalidOperationException("Only pending appointments can be cancelled.");

        appointment.Status = AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CancelByStaffAsync(int appointmentId)
    {
        var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        if (appointment.Status != AppointmentStatus.Pending && appointment.Status != AppointmentStatus.Approved)
        {
            throw new InvalidOperationException( "Only pending or approved appointments can be cancelled.");
        }

        appointment.Status = AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync();

        return true;
    }

    private async Task<AppointmentResponseDto> GetResponseAsync(int id)
    {
        var appointment = await _context.Appointments.AsNoTracking()
            .Include(a => a.Patient).ThenInclude(p => p.User).Include(a => a.Doctor).ThenInclude(d => d.User).FirstAsync(a => a.Id == id);
        return MapToDto(appointment);
    }

    private static AppointmentResponseDto MapToDto(
        Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            PatientName = appointment.Patient.User.FullName,
            DoctorUserId = appointment.DoctorUserId,
            DoctorName = appointment.Doctor.User.FullName,
            AppointmentDate = appointment.AppointmentDate,
            Reason = appointment.Reason,
            Status = appointment.Status.ToString()
        };
    }
}

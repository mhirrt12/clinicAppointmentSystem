
using ClinicAppointmentSystem3.Data.Context;
using ClinicAppointmentSystem3.BusinesssApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem3.BusinesssApi.Controllers;

[ApiController]
[Route("api/available-doctors")]
[Authorize(Roles = "Patient")]
public class AvailableDoctorsController : ControllerBase
{
    private readonly AppDbContext _context;
    public AvailableDoctorsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAvailableDoctors( [FromQuery] DateTime appointmentDate)
    {
        if (appointmentDate <= DateTime.Now)
        {
            return BadRequest(new
            {
                message = "Please select a future date and time."
            });
        }

        const int durationMinutes = 30;

        DateTime appointmentEnd = appointmentDate.AddMinutes(durationMinutes);

        DateTime earliestPossibleStart = appointmentDate.AddMinutes(-durationMinutes);

        var doctors = await _context.Doctors .Where(doctor =>
                _context.DoctorAvailabilities.Any(schedule => schedule.DoctorUserId == doctor.UserId && schedule.Day == appointmentDate.DayOfWeek &&
                    schedule.IsAvailable && schedule.StartTime <= appointmentDate.TimeOfDay && schedule.EndTime >= appointmentEnd.TimeOfDay
                )

                && !_context.Appointments.Any(appointment => appointment.DoctorUserId == doctor.UserId &&
                    (appointment.Status == Data.Entities.AppointmentStatus.Pending || appointment.Status == Data.Entities.AppointmentStatus.Approved) &&
                    appointment.AppointmentDate > earliestPossibleStart && appointment.AppointmentDate < appointmentEnd
                )
            ) .Select(doctor => new
            { doctor.Id, doctor.UserId, FullName = doctor.User.FullName, doctor.Specialization, doctor.Gender,doctor.Phone, doctor.Email}).ToListAsync();

        return Ok(doctors);
    }
}

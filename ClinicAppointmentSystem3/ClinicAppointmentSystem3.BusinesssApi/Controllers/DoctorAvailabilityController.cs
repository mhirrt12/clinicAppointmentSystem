using System.Security.Claims;
using ClinicAppointmentSystem3.Data.Context;
using ClinicAppointmentSystem3.Data.Entities;
using ClinicAppointmentSystem3.BusinesssApi.DTOs.Availability;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem3.BusinesssApi.Controllers;

[ApiController]
[Route("api/doctor-availability")]
[Authorize(Roles = "Doctor")]
public class DoctorAvailabilityController : ControllerBase
{
    private readonly AppDbContext _context;
    public DoctorAvailabilityController(AppDbContext context)
    {
        _context = context;
    }

    private int CurrentDoctorUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("my")]
    public async Task<IActionResult> GetMySchedule()
    {
        int doctorUserId = CurrentDoctorUserId;

        var schedules = await _context.DoctorAvailabilities .Where(s => s.DoctorUserId == doctorUserId).OrderBy(s => s.Day).Select(s => new
            { s.Id, s.Day, s.StartTime, s.EndTime, s.IsAvailable }).ToListAsync();

        return Ok(schedules);
    }

    [HttpPost]
    public async Task<IActionResult> SaveSchedule( SaveDoctorAvailabilityDto dto)
    {
        if (dto.IsAvailable && dto.EndTime <= dto.StartTime)
            return BadRequest(new  {
                message = "End time must be later than start time."
            });

        int doctorUserId = CurrentDoctorUserId;

        var schedule = await _context.DoctorAvailabilities.FirstOrDefaultAsync(s => s.DoctorUserId == doctorUserId && s.Day == dto.Day);

        if (schedule == null)
        {
            schedule = new DoctorAvailability
            {
                DoctorUserId = doctorUserId,
                Day = dto.Day
            };

            _context.DoctorAvailabilities.Add(schedule);
        }

        schedule.StartTime = dto.StartTime;
        schedule.EndTime = dto.EndTime;
        schedule.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Schedule saved successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSchedule(int id)
    {
        int doctorUserId = CurrentDoctorUserId;

        var schedule = await _context.DoctorAvailabilities.FirstOrDefaultAsync(s => s.Id == id && s.DoctorUserId == doctorUserId);

        if (schedule == null)
            return NotFound(new { message = "Schedule not found." });

        _context.DoctorAvailabilities.Remove(schedule);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Schedule deleted successfully." });
    }
}
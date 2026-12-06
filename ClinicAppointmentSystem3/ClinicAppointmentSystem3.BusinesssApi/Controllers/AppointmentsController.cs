using System.Security.Claims;
using ClinicAppointmentSystem3.BusinesssApi.DTOs.Appointments;
using ClinicAppointmentSystem3.BusinesssApi.Services;
using ClinicAppointmentSystem3.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointmentSystem3.BusinesssApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> Create(CreateAppointmentDto dto)
    {
        try
        {
            var result = await _appointmentService.CreateAsync(CurrentUserId, dto);
            return CreatedAtAction(nameof(GetMyAppointments), result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _appointmentService.GetAllAsync());
    }

    [HttpGet("my")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> GetMyAppointments()
    {
        return Ok(await _appointmentService.GetForPatientAsync(CurrentUserId));
    }

    [HttpGet("doctor")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> GetDoctorAppointments()
    {
        return Ok(await _appointmentService.GetForDoctorAsync(CurrentUserId));
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Staff,Doctor")]
    public async Task<IActionResult> UpdateStatus( int id, UpdateAppointmentStatusDto dto)
    {
        try
        {
            if (User.IsInRole("Doctor"))
            {
                var assigned = await _appointmentService.GetForDoctorAsync(CurrentUserId);
                if (!assigned.Any(a => a.Id == id))
                    return Forbid();
            }
            var updated = await _appointmentService.UpdateStatusAsync(id, dto.Status);

            if (!updated)
                return NotFound(new { message = "Appointment not found." });

            return Ok(new { message = "Appointment status updated successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/cancel")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            var cancelled = await _appointmentService.CancelByPatientAsync( id, CurrentUserId);

            if (!cancelled)
                return NotFound(new { message = "Appointment not found." });

            return Ok(new { message = "Appointment cancelled successfully." });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
    [HttpPatch("{id}/reschedule")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> RescheduleByPatient(
        int id,
        RescheduleAppointmentDto dto)
    {
        try
        {
            var result = await _appointmentService.RescheduleByPatientAsync( id, CurrentUserId, dto);

            if (!result)
                return NotFound(new { message = "Appointment not found." });

            return Ok(new { message = "Appointment rescheduled successfully." });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/staff-reschedule")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> RescheduleByStaff( int id, RescheduleAppointmentDto dto)
    {
        try
        {
            var result = await _appointmentService.RescheduleByStaffAsync(id, dto);

            if (!result)
                return NotFound(new { message = "Appointment not found." });

            return Ok(new { message = "Appointment rescheduled successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id}/staff-cancel")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> CancelByStaff(int id)
    {
        try
        {
            var cancelled = await _appointmentService.CancelByStaffAsync(id);

            if (!cancelled)
                return NotFound(new { message = "Appointment not found." });

            return Ok(new
            {
                message = "Appointment cancelled successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
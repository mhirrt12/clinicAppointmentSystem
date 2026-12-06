
using ClinicAppointmentSystem3.BusinesssApi.DTOs;
using ClinicAppointmentSystem3.BusinesssApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointmentSystem3.BusinesssApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Staff")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _doctorService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);

        if (doctor == null)
            return NotFound(new { Message = "Doctor not found." });

        return Ok(doctor);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateDoctorDto dto)
    {
        try
        {
            bool updated = await _doctorService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { Message = "Doctor not found." });

            return Ok(new { Message = "Doctor updated successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { Message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            bool deleted = await _doctorService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { Message = "Doctor not found." });

            return Ok(new { Message = "Doctor deleted successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { Message = ex.Message });
        }
    }
}

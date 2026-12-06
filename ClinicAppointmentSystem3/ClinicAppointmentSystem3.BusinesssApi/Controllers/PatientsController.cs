
using ClinicAppointmentSystem3.BusinesssApi.DTOs;
using ClinicAppointmentSystem3.BusinesssApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointmentSystem3.BusinesssApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Staff")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var patients = await _patientService.GetAllAsync();
        return Ok(patients);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdatePatientDto dto)
    {
        try
        {
            bool updated = await _patientService.UpdateAsync(id, dto);
            if (!updated)
            {
                return NotFound(new
                {
                    Message = "Patient not found."
                });
            }

            return Ok(new
            {
                Message = "Patient updated successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                Message = ex.Message
            });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var patient = await _patientService.GetByIdAsync(id);
        if (patient == null)
        {
            return NotFound(new {
                Message = "Patient not found."
            });
        }

        return Ok(patient);


    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            bool deleted = await _patientService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    Message = "Patient not found."
                });
            }

            return Ok(new
            {
                Message = "Patient deleted successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                Message = ex.Message
            });
        }
    }
}

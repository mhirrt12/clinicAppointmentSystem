
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointmentSystem3.BusinesssApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthTestController : ControllerBase
{
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetCurrentUser()
    {
        return Ok(new
        {
            UserId = User.FindFirstValue( ClaimTypes.NameIdentifier), FullName = User.FindFirstValue(ClaimTypes.Name), Role = User.FindFirstValue( ClaimTypes.Role)
        });
    }

    [HttpGet("patient-area")]
    [Authorize(Roles = "Patient")]
    public IActionResult GetPatientArea()
    {
        return Ok(new
        {
            Message = "Welcome to the Patient area.",
            Role = User.FindFirstValue(ClaimTypes.Role)
        });
    }

}


using ClinicAppointmentSystem3.BusinesssApi.DTOs;
using ClinicAppointmentSystem3.BusinesssApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ClinicAppointmentSystem3.BusinesssApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _userService.RegisterAsync(dto);

        if (!result.Success)
        {
            return Conflict(result);
        }

        return Ok(result);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _userService.LoginAsync(dto);

        if (!result.Success)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }
    [HttpPost("doctors")]
    [Authorize(Roles = "Staff")]
    public async Task<IActionResult> CreateDoctor(CreateDoctorDto dto)
    {
        var result = await _userService.CreateDoctorAsync(dto);

        if (!result.Success)
        {
            return Conflict(result);
        }

        return Ok(result);
    }
}


using ClinicAppointmentSystem3.BusinesssApi.DTOs;
using ClinicAppointmentSystem3.Data.Context;
using ClinicAppointmentSystem3.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public UserService( AppDbContext context, IPasswordHasher<User> passwordHasher,IJwtTokenService jwtTokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        string username = dto.Username.Trim();
        bool usernameExists = await _context.Users.AnyAsync(u => u.Username == username);

        if (usernameExists)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Username already exists."
            };
        }
        bool emailExists = await _context.Patients.AnyAsync(p => p.Email == dto.Email.Trim());

        if (emailExists)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Email already exists."
            };
        }

        bool phoneExists = await _context.Patients.AnyAsync(p => p.Phone == dto.Phone.Trim());

        if (phoneExists)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Phone number already exists."
            };
        }
        var user = new User{
            FullName = dto.FullName.Trim(),
            Username = username,
            Role = "Patient"
        };
        user.PasswordHash = _passwordHasher.HashPassword( user, dto.Password);

        var patient = new Patient{
            User = user,
            Age = dto.Age,
            Gender = dto.Gender.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email.Trim()
        };
        _context.Users.Add(user);
        _context.Patients.Add(patient);

        await _context.SaveChangesAsync();
        return new AuthResponseDto
        {
            Success = true,
            Message = "Patient registered successfully."
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        string username = dto.Username.Trim();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Invalid username or password."
            };
        }
        var verificationResult = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash,dto.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return new AuthResponseDto{
                Success = false, Message = "Invalid username or password."
            };
        }

        string token = _jwtTokenService.GenerateToken(user);
        return new AuthResponseDto {
            Success = true,
            Message = "Login successful.",
            UserId = user.Id,
            FullName = user.FullName,
            Role = user.Role,
            Token = token
        };
    }

    public async Task<AuthResponseDto> CreateDoctorAsync(CreateDoctorDto dto)
    {
        string username = dto.Username.Trim();
        bool usernameExists = await _context.Users.AnyAsync(u => u.Username == username);

        if (usernameExists)
        {
            return new AuthResponseDto
            {
                Success = false, Message = "Username already exists."
            };
        }

        var user = new User {
            FullName = dto.FullName.Trim(),
            Username = username,
            Role = "Doctor"
        };

        user.PasswordHash = _passwordHasher.HashPassword( user, dto.Password);

        var doctor = new Doctor {
            User = user,
            Specialization = dto.Specialization.Trim(),
            Gender = dto.Gender.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email.Trim()
        };

        _context.Users.Add(user);
        _context.Doctors.Add(doctor);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Success = true,
            Message = "Doctor account created successfully.",
            UserId = user.Id,
            FullName = user.FullName,
            Role = user.Role
        };
    }

}

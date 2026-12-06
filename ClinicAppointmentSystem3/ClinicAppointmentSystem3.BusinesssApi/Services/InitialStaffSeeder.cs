
using ClinicAppointmentSystem3.Data.Context;
using ClinicAppointmentSystem3.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public class InitialStaffSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;
    public InitialStaffSeeder( AppDbContext context, IPasswordHasher<User> passwordHasher,IConfiguration configuration)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task SeedAsync()
    {
        string? fullName = _configuration["InitialStaff:FullName"];
        string? username = _configuration["InitialStaff:Username"];
        string? password = _configuration["InitialStaff:Password"];

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        username = username.Trim();
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (existingUser != null)
        {
            if (existingUser.Role != "Staff")
            {
                throw new InvalidOperationException("The configured Staff username belongs to a non-Staff account.");
            }

            return; 
        }

        var staff = new User {
            FullName = fullName.Trim(),
            Username = username,
            Role = "Staff"
        };

        staff.PasswordHash = _passwordHasher.HashPassword(staff, password);
        _context.Users.Add(staff);
        await _context.SaveChangesAsync();
    }
}

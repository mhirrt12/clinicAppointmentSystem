using ClinicAppointmentSystem3.BusinesssApi.DTOs;
using ClinicAppointmentSystem3.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public class PatientService : IPatientService
{
    private readonly AppDbContext _context;

    public PatientService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<PatientResponseDto>> GetAllAsync()
    {
        return await _context.Patients.AsNoTracking().Select(p => new PatientResponseDto
            {
                Id = p.Id, UserId = p.UserId,
                FullName = p.User.FullName, Age = p.Age,
                Gender = p.Gender, Phone = p.Phone, Email = p.Email
            }).ToListAsync();
    }

    public async Task<PatientResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Patients
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PatientResponseDto
            {
                Id = p.Id,
                UserId = p.UserId,
                FullName = p.User.FullName,
                Age = p.Age,
                Gender = p.Gender,
                Phone = p.Phone,
                Email = p.Email
            })
            .FirstOrDefaultAsync();
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var patient = await _context.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null)
        {
            return false;
        }

        bool hasAppointments = await _context.Appointments.AnyAsync(a => a.PatientId == id);

        if (hasAppointments)
        {
            throw new InvalidOperationException("Cannot delete this patient because appointment records exist.");
        }

        _context.Patients.Remove(patient);
        _context.Users.Remove(patient.User);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto)
    {
        var patient = await _context.Patients.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null)
        {
            return false;
        }

        string email = dto.Email.Trim();
        string phone = dto.Phone.Trim();

        bool emailExists = await _context.Patients.AnyAsync(p => p.Id != id && p.Email == email);

        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        bool phoneExists = await _context.Patients.AnyAsync(p => p.Id != id && p.Phone == phone);

        if (phoneExists)
        {
            throw new InvalidOperationException("Phone number already exists.");
        }

        patient.User.FullName = dto.FullName.Trim();
        patient.Age = dto.Age;
        patient.Gender = dto.Gender.Trim();
        patient.Email = email;
        patient.Phone = phone;

        await _context.SaveChangesAsync();
        return true;
    }

}
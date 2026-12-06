
using ClinicAppointmentSystem3.BusinesssApi.DTOs;
using ClinicAppointmentSystem3.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointmentSystem3.BusinesssApi.Services;

public class DoctorService : IDoctorService
{
    private readonly AppDbContext _context;
    public DoctorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DoctorResponseDto>> GetAllAsync()
    {
        return await _context.Doctors
            .AsNoTracking() .Select(d => new DoctorResponseDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FullName = d.User.FullName,
                Specialization = d.Specialization,
                Gender = d.Gender,
                Phone = d.Phone,
                Email = d.Email
            }).ToListAsync();
    }

    public async Task<DoctorResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Doctors.AsNoTracking().Where(d => d.Id == id).Select(d => new DoctorResponseDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FullName = d.User.FullName,
                Specialization = d.Specialization,
                Gender = d.Gender,
                Phone = d.Phone,
                Email = d.Email
            }).FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto)
    {
        var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null)
            return false;

        string email = dto.Email.Trim();
        string phone = dto.Phone.Trim();

        bool emailExists = await _context.Doctors.AnyAsync(d => d.Id != id && d.Email == email);
        if (emailExists)
            throw new InvalidOperationException("Email already exists.");

        bool phoneExists = await _context.Doctors.AnyAsync(d => d.Id != id && d.Phone == phone);
        if (phoneExists)
            throw new InvalidOperationException("Phone number already exists.");

        doctor.User.FullName = dto.FullName.Trim();
        doctor.Specialization = dto.Specialization.Trim();
        doctor.Gender = dto.Gender.Trim();
        doctor.Phone = phone;
        doctor.Email = email;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var doctor = await _context.Doctors.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null)
            return false;

        bool hasAppointments = await _context.Appointments.AnyAsync(a => a.DoctorUserId == doctor.UserId);

        if (hasAppointments)
        {
            throw new InvalidOperationException("Cannot delete this doctor because appointment records exist.");
        }

        _context.Doctors.Remove(doctor);
        _context.Users.Remove(doctor.User);

        await _context.SaveChangesAsync();
        return true;
    }
}

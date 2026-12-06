
using ClinicAppointmentSystem3.Data.Entities;
using Microsoft.EntityFrameworkCore;


namespace ClinicAppointmentSystem3.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<DoctorAvailability> DoctorAvailabilities { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>() .HasIndex(u => u.Username) .IsUnique();
        modelBuilder.Entity<Patient>().HasOne(p => p.User).WithOne(u => u.Patient).HasForeignKey<Patient>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Doctor>().HasOne(d => d.User).WithOne(u => u.Doctor).HasForeignKey<Doctor>(d => d.UserId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Appointment>().HasOne(a => a.Patient).WithMany().HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>().HasOne(a => a.Doctor).WithMany().HasForeignKey(a => a.DoctorUserId).HasPrincipalKey(d => d.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DoctorAvailability>().HasOne(a => a.Doctor).WithMany().HasForeignKey(a => a.DoctorUserId).HasPrincipalKey(d => d.UserId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Doctor>().HasIndex(d => d.UserId).IsUnique();
        modelBuilder.Entity<DoctorAvailability>().ToTable(table => table.HasCheckConstraint("CK_DoctorAvailability_TimeRange", "[EndTime] > [StartTime]"));
        modelBuilder.Entity<Patient>().HasIndex(p => p.Email).IsUnique();
        modelBuilder.Entity<Patient>().HasIndex(p => p.Phone).IsUnique();
    }

}

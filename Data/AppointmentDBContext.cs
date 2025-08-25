using MedicalAppointmentSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.API.Data
{
    public class AppointmentDBContext : DbContext
    {
        public AppointmentDBContext(DbContextOptions<AppointmentDBContext> options) : base(options) { }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<PrescriptionDetail> PrescriptionDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Appointment -> PrescriptionDetails (1-to-many)
            modelBuilder.Entity<Appointment>()
                .HasMany(a => a.PrescriptionDetails)
                .WithOne(p => p.Appointment)
                .HasForeignKey(p => p.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

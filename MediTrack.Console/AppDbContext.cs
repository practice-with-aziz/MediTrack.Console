using Microsoft.EntityFrameworkCore;

namespace MediTrack.Console
{
    public class AppDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=Zishan-Ansari\\SQLEXPRESS;Database=MediTrack;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}

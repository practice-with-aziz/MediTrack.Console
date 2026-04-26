
using MediTrack.Console;
using Microsoft.EntityFrameworkCore;

using (var context = new AppDbContext())
{
   

    if (!context.Appointments.Any())
    {
        var doc = new Doctor { DoctorName = "Dr. Zishan", Specialization = "Neurology" };
        var pat = new Patient { FullName = "Ayaan", Age = 21, BloodGroup = "O+" };

        var appt = new Appointment
        {
            AppointmentDate = DateOnly.FromDateTime(DateTime.Now),
            Doctor = doc,
            Patient = pat
        };

        context.Appointments.Add(appt);
        context.SaveChanges();
    }


    var appointments = context.Appointments
                        .AsNoTracking()
                       .Include(a => a.Patient)
                       .Include(a => a.Doctor)
                       .ToList();

    foreach (var a in appointments)
    {
        Console.WriteLine($"Date: {a.AppointmentDate} | Patient: {a.Patient.FullName} | Doctor: {a.Doctor.DoctorName}");
    }

}
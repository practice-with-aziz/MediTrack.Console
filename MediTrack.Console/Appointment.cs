namespace MediTrack.Console
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateOnly AppointmentDate { get; set; }

        // Foreign keys
        public int PatientId { get; set; }
        public int DoctorId { get; set; }

        // Navigation keys
        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
    }
}

namespace MediTrack.Console
{
    public class Doctor
    {
        public int Id { get; set; }
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
}

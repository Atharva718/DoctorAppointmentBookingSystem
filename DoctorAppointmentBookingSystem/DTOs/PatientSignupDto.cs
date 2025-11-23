namespace DoctorAppointmentBookingSystem.DTOs
{
    public class PatientSignupDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        // Add these fields
        public int Age { get; set; }
        public string Gender { get; set; }
    }
}

namespace DoctorAppointmentBookingSystem.DTOs
{
    public class DoctorAppointmentResponseDto
    {
        public Guid AppointmentId { get; set; }
        public string PatientName { get; set; }
        public DateTime? SlotDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string Status { get; set; }
    }
}

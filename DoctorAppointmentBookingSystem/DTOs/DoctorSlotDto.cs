namespace DoctorAppointmentBookingSystem.DTOs
{
    public class DoctorSlotDto
    {
        public Guid DoctorId { get; set; }   // userId of doctor
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

    }
}

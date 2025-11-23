using System;

namespace DoctorAppointmentBookingSystem.DTOs
{
    public class AppointmentDto
    {
        public Guid AppointmentId { get; set; }
        public DateTime Date { get; set; } // Date of slot
        public TimeSpan StartTime { get; set; } // TimeSpan from Slot entity
        public TimeSpan EndTime { get; set; }   // TimeSpan from Slot entity
        public bool IsBooked { get; set; }
        public Guid DoctorId { get; set; }
        public string DoctorName { get; set; }
    }

    public class BookAppointmentDto
    {
        public Guid PatientId { get; set; }
        public Guid SlotId { get; set; }
    }

    public class UpdateAppointmentStatusDto
    {
        public Guid AppointmentId { get; set; }
        public string Status { get; set; } // Visited / Cancelled
    }
}

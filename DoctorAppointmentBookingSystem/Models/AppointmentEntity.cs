using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointmentBookingSystem.Models
{
    public class AppointmentEntity
    {
        [Key]
        public Guid AppointmentId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PatientId { get; set; }

        [ForeignKey(nameof(PatientId))]
        public UserEntity Patient { get; set; }

        [Required]
        public Guid SlotId { get; set; }

        [ForeignKey(nameof(SlotId))]
        public DoctorSlotEntity Slot { get; set; }

        [Required]
        public string Status { get; set; } = "Booked"; // Booked, Visited, Cancelled
    }
}

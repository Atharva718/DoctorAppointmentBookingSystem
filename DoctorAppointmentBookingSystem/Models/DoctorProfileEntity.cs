using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoctorAppointmentBookingSystem.Models
{
    public class DoctorProfileEntity
    {
        [Key]
        public Guid DoctorProfileId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public UserEntity User { get; set; }

        [Required]
        public string Name { get; set; }

        public string Specialization { get; set; }

        public int Experience { get; set; }
    }
}

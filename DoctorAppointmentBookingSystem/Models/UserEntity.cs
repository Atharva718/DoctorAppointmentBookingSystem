using System.ComponentModel.DataAnnotations;

namespace DoctorAppointmentBookingSystem.Models
{
    public enum Role
    {
        Patient,
        Doctor,
        Admin
    }

    public class UserEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public Role Role { get; set; }
    }
}

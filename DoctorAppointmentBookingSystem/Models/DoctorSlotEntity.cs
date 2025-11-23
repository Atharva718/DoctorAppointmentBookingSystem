using DoctorAppointmentBookingSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class DoctorSlotEntity
{
    [Key]
    public Guid SlotId { get; set; } = Guid.NewGuid(); // GUID primary key

    [Required]
    public Guid DoctorId { get; set; }

    [ForeignKey(nameof(DoctorId))]
    public UserEntity Doctor { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    public bool IsBooked { get; set; } = false;

    public ICollection<AppointmentEntity> Appointments { get; set; } // optional
}

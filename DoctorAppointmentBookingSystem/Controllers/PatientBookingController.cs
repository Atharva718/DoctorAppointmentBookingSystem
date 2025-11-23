using DoctorAppointmentBookingSystem.Context;
using DoctorAppointmentBookingSystem.DTOs;
using DoctorAppointmentBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientBookingController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PatientBookingController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Book appointment
        [HttpPost("Book")]
        public async Task<IActionResult> BookAppointment(BookAppointmentDto dto)
        {
            var slot = await _db.DoctorSlots.FirstOrDefaultAsync(s => s.SlotId == dto.SlotId);
            if (slot == null)
                return NotFound("Slot not found");

            if (slot.IsBooked)
                return BadRequest("Slot is already booked");

            var appointment = new AppointmentEntity
            {
                PatientId = dto.PatientId,
                SlotId = dto.SlotId,
                Status = "Booked"
            };

            slot.IsBooked = true;

            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Appointment booked successfully" });
        }

        // Get appointments for a patient
        [HttpGet("Patient/{patientId}")]
        public async Task<IActionResult> GetPatientAppointments(Guid patientId)
        {
            var appointments = await _db.Appointments
                .Include(a => a.Slot)
                .ThenInclude(s => s.Doctor)
                .Where(a => a.PatientId == patientId)
                .Select(a => new AppointmentDto
                {
                    AppointmentId = a.AppointmentId,
                    Date = a.Slot.Date,
                    StartTime = a.Slot.StartTime, // TimeSpan
                    EndTime = a.Slot.EndTime,     // TimeSpan
                    IsBooked = a.Slot.IsBooked,
                    DoctorId = a.Slot.Doctor.Id,
                    DoctorName = a.Slot.Doctor.Name
                })
                .ToListAsync();

            return Ok(appointments);
        }
    }
}

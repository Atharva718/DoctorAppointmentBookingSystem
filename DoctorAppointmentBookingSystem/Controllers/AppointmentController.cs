using DoctorAppointmentBookingSystem.Context;
using DoctorAppointmentBookingSystem.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // -------------------------------------
        // 1️⃣ Doctor updates appointment status
        // -------------------------------------
        [HttpPut("update-status")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> UpdateStatus(UpdateAppointmentStatusDto dto)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == dto.AppointmentId);

            if (appointment == null)
                return NotFound("Appointment not found");

            if (dto.Status != "Visited" && dto.Status != "Cancelled")
                return BadRequest("Status must be Visited or Cancelled");

            appointment.Status = dto.Status;

            await _context.SaveChangesAsync();

            return Ok($"Appointment marked as {dto.Status}");
        }

        // -------------------------------------
        // 2️⃣ Get all appointments for a doctor
        // -------------------------------------
        [HttpGet("doctor/{doctorId}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetDoctorAppointments(Guid doctorId)
        {
            var list = await _context.Appointments
                .Include(a => a.Slot)
                .Include(a => a.Patient)
                .Where(a => a.Slot.DoctorId == doctorId)
                .Select(a => new DoctorAppointmentResponseDto
                {
                    AppointmentId = a.AppointmentId,
                    PatientName = a.Patient.Name,
                    SlotDate = a.Slot.Date,
                    StartTime = a.Slot.StartTime,
                    EndTime = a.Slot.EndTime,
                    Status = a.Status
                })
                .ToListAsync();

            return Ok(list);
        }

        // -------------------------------------
        // 3️⃣ Get all appointments for a patient
        // -------------------------------------
        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> GetPatientAppointments(Guid patientId)
        {
            try
            {
                var appointments = await _context.Appointments
                    .Include(a => a.Slot)
                    .Include(a => a.Slot.Doctor)
                    .Where(a => a.PatientId == patientId)
                    .ToListAsync();

                var result = appointments.Select(a => new
                {
                    a.AppointmentId,
                    Status = a.Status,
                    DoctorName = a.Slot.Doctor.Name,
                    DoctorEmail = a.Slot.Doctor.Email,
                    Date = a.Slot.Date,
                    StartTime = a.Slot.StartTime.ToString(@"hh\:mm"),
                    EndTime = a.Slot.EndTime.ToString(@"hh\:mm")
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}

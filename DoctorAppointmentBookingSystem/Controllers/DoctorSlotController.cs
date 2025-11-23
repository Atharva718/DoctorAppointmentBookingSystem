using DoctorAppointmentBookingSystem.Context;
using DoctorAppointmentBookingSystem.DTOs;
using DoctorAppointmentBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Controllers
{
    [Authorize(Roles = "Doctor")]   // Only doctors can access this controller
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorSlotController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public DoctorSlotController(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Doctor creates a new available slot
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> CreateSlot(DoctorSlotDto dto)
        {
            // Check if the new slot conflicts with any existing slot of the same doctor on the same date
            bool isConflicting = await _db.DoctorSlots.AnyAsync(s =>
                s.DoctorId == dto.DoctorId &&
                s.Date.Date == dto.Date.Date &&
                ((dto.StartTime < s.EndTime) && (s.StartTime < dto.EndTime))
            );

            if (isConflicting)
            {
                return BadRequest("The slot conflicts with an existing slot.");
            }

            var slot = new DoctorSlotEntity
            {
                DoctorId = dto.DoctorId,
                Date = dto.Date.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                IsBooked = false
            };

            _db.DoctorSlots.Add(slot);
            await _db.SaveChangesAsync();

            return Ok("Slot created successfully.");
        }

        /// <summary>
        /// Get all slots for a specific doctor
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetSlots(Guid doctorId)
        {
            var slots = await _db.DoctorSlots
                .Where(s => s.DoctorId == doctorId)
                .OrderBy(s => s.Date)
                .ThenBy(s => s.StartTime)
                .ToListAsync();

            return Ok(slots);
        }

        /// <summary>
        /// Optional: Get all available slots for all doctors (for patients to book)
        /// </summary>
        [AllowAnonymous] // Patients or anyone can view
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableSlots()
        {
            var slots = await _db.DoctorSlots
                .Where(s => !s.IsBooked)
                .OrderBy(s => s.Date)
                .ThenBy(s => s.StartTime)
                .ToListAsync();

            return Ok(slots);
        }
    }
}

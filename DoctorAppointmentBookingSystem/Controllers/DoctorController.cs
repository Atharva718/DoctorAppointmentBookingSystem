using DoctorAppointmentBookingSystem.Context;
using DoctorAppointmentBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public DoctorController(ApplicationDbContext db) { _db = db; }

        // ----------------------------
        // 1️⃣ Get all doctors (for patients to book)
        // ----------------------------
        [HttpGet("All")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _db.DoctorProfiles
                .Include(d => d.User)
                .Select(d => new
                {
                    doctorId = d.DoctorProfileId,
                    name = d.Name,
                    specialization = d.Specialization,
                    experience = d.Experience,
                    userId = d.UserId
                })
                .ToListAsync();

            return Ok(doctors);
        }

        // ----------------------------
        // 2️⃣ Get doctor by ID
        // ----------------------------
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDoctorById(Guid id)
        {
            var doctor = await _db.DoctorProfiles
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.DoctorProfileId == id);

            if (doctor == null) return NotFound("Doctor not found");

            return Ok(new
            {
                doctorId = doctor.DoctorProfileId,
                fullName = doctor.Name,
                specialization = doctor.Specialization,
                experience = doctor.Experience,
            });
        }

        // ----------------------------
        // 3️⃣ Get available slots with doctor info
        

        // ----------------------------
        // 4️⃣ Get personal doctor info (only for doctor)
        // ----------------------------
        [HttpGet("Me")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetMyInfo()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
                return Unauthorized();

            Guid userId = Guid.Parse(userIdClaim);

            var doctor = await _db.DoctorProfiles
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null) return NotFound("Doctor not found");

            return Ok(new
            {
                doctorId = doctor.DoctorProfileId,
                fullName = doctor.Name,
                specialization = doctor.Specialization,
                experience = doctor.Experience,
            });
        }
    }
}

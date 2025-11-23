using DoctorAppointmentBookingSystem.Context;
using DoctorAppointmentBookingSystem.DTOs;
using DoctorAppointmentBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorSignupController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public DoctorSignupController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Register(DoctorSignupDto dto)
        {
            // Check duplicate email
            var exists = await _db.Users.AnyAsync(x => x.Email == dto.Email);
            if (exists)
                return BadRequest("Email already registered");

            // Create User Entry
            var user = new UserEntity
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = Role.Doctor
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // Create Doctor Profile
            var doctor = new DoctorProfileEntity
            {
                UserId = user.Id,
                Name = dto.Name,  // ⭐ FIX ADDED — REQUIRED COLUMN
                Specialization = dto.Specialization,
                Experience = dto.Experience
            };

            _db.DoctorProfiles.Add(doctor);
            await _db.SaveChangesAsync();

            return Ok("Doctor registered successfully");
        }
    }
}

using DoctorAppointmentBookingSystem.Context;
using DoctorAppointmentBookingSystem.DTOs;
using DoctorAppointmentBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientSignupController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PatientSignupController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Register(PatientSignupDto dto)
        {
            var exists = await _db.Users.AnyAsync(x => x.Email == dto.Email);
            if (exists)
                return BadRequest("Email already registered");

            var user = new UserEntity
            {
                Name = dto.Name,
                Email = dto.Email,
                //PasswordHash = BCrypt.Net.HashPassword(dto.Password),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),

                Role = Role.Patient
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var patient = new PatientProfileEntity
            {
                UserId = user.Id,
                Age = dto.Age,
                Gender = dto.Gender
            };

            _db.PatientProfiles.Add(patient);  // ✔ FIXED NAME
            await _db.SaveChangesAsync();

            return Ok("Patient registered successfully");
        }
    }
}

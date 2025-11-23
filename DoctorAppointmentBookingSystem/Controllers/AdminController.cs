using DoctorAppointmentBookingSystem.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------------------------------------------
        // 1️⃣ GET ALL DOCTORS (PAGINATED)
        // ------------------------------------------------------
        [HttpGet("doctors")]
        public async Task<IActionResult> GetDoctors(int page = 1, int pageSize = 10)
        {
            var query = _context.DoctorProfiles
                .Include(d => d.User)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderBy(d => d.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new
                {
                    d.DoctorProfileId,
                    d.Name,
                    d.Specialization,
                    d.Experience,
                    Email = d.User.Email
                })
                .ToListAsync();

            return Ok(new
            {
                totalRecords = totalCount,
                currentPage = page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                doctors = data
            });
        }

        // ------------------------------------------------------
        // 2️⃣ GET ALL PATIENTS (PAGINATED)
        // ------------------------------------------------------
        [HttpGet("patients")]
        public async Task<IActionResult> GetPatients(int page = 1, int pageSize = 10)
        {
            var query = _context.PatientProfiles
                .Include(p => p.User)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderBy(p => p.User.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new
                {
                    p.Id,
                    Name = p.User.Name,        // FIXED
                    Email = p.User.Email,      // FIXED
                    Age = p.Age,
                    Gender = p.Gender
                })
                .ToListAsync();

            return Ok(new
            {
                totalRecords = totalCount,
                currentPage = page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                patients = data
            });
        }


        // ------------------------------------------------------
        // 3️⃣ GET ALL APPOINTMENTS (PAGINATED)
        // ------------------------------------------------------
        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointments(int page = 1, int pageSize = 10)
        {
            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Slot)
                .ThenInclude(s => s.Doctor)
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(a => a.Slot.Date)
                .ThenBy(a => a.Slot.StartTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new
                {
                    a.AppointmentId,
                    a.Status,

                    DoctorName = a.Slot.Doctor.Name,
                    PatientName = a.Patient.Name,

                    Date = a.Slot.Date,
                    StartTime = a.Slot.StartTime,
                    EndTime = a.Slot.EndTime
                })
                .ToListAsync();

            return Ok(new
            {
                totalRecords = totalCount,
                currentPage = page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                appointments = data
            });
        }
    }
}

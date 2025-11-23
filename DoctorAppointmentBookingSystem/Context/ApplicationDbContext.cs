using DoctorAppointmentBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointmentBookingSystem.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<DoctorProfileEntity> DoctorProfiles { get; set; }
        public DbSet<PatientProfileEntity> PatientProfiles { get; set; }
        public DbSet<DoctorSlotEntity> DoctorSlots { get; set; }
        public DbSet<AppointmentEntity> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique Email
            modelBuilder.Entity<UserEntity>()
                .HasIndex(u => u.Email).IsUnique();

            // One-to-One: User -> DoctorProfile
            modelBuilder.Entity<DoctorProfileEntity>()
                .HasOne(d => d.User)
                .WithOne()
                .HasForeignKey<DoctorProfileEntity>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-One: User -> PatientProfile
            modelBuilder.Entity<PatientProfileEntity>()
                .HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<PatientProfileEntity>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // DoctorSlot -> Doctor(User)
            modelBuilder.Entity<DoctorSlotEntity>()
                .HasOne(s => s.Doctor)
                .WithMany()
                .HasForeignKey(s => s.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> Slot
            modelBuilder.Entity<AppointmentEntity>()
                .HasOne(a => a.Slot)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.SlotId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment -> Patient(User)
            modelBuilder.Entity<AppointmentEntity>()
                .HasOne(a => a.Patient)
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

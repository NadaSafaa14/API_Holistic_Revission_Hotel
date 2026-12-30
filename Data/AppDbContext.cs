using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ApiExam8.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base (options)
        {
        }

        public DbSet<Guest> Guests { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Room> Rooms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Guest>()
                .HasMany(g => g.Staffs)
                .WithMany(s => s.Guests)
                .UsingEntity(gs => gs.ToTable("Guest_Staff"));

            modelBuilder.Entity<Guest>()
                .HasOne(g => g.Room)
                .WithOne(r => r.Guest)
                .HasForeignKey<Guest>(g => g.RoomId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Department>()
                .HasMany(d => d.StaffMembers)
                .WithOne(s => s.Department)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique();


            // Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Reception", Description = "Guest reception and assistance" },
                new Department { Id = 2, Name = "Housekeeping", Description = "Room cleaning and maintenance" },
                new Department { Id = 3, Name = "Restaurant", Description = "Food and beverage services" }
            );

            // Staff
            modelBuilder.Entity<Staff>().HasData(
                new Staff { Id = 1, Name = "Ahmed Ali", Email = "ahmed@hotel.com", DepartmentId = 1 },
                new Staff { Id = 2, Name = "Mona Hassan", Email = "mona@hotel.com", DepartmentId = 1 },
                new Staff { Id = 3, Name = "Omar Khaled", Email = "omar@hotel.com", DepartmentId = 2 },
                new Staff { Id = 4, Name = "Sara Mohamed", Email = "sara@hotel.com", DepartmentId = 3 }
            );

            // Rooms
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, RoomNumber = "101", Type = "Single" },
                new Room { Id = 2, RoomNumber = "102", Type = "Double" },
                new Room { Id = 3, RoomNumber = "201", Type = "Suite" }
            );

            // Guests
            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "Ali Hassan", Email = "ali@gmail.com", RoomId = 1 },
                new Guest { Id = 2, Name = "Nour Ahmed", Email = "nour@gmail.com", RoomId = 2 },
                new Guest { Id = 3, Name = "Mariam Samir", Email = "mariam@gmail.com", RoomId = 3 }
            );
        }
    }
}

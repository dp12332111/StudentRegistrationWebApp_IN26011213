using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentRegistrationWebApp.Models;

namespace StudentRegistrationWebApp.Data
{
    // Inheriting from IdentityDbContext<ApplicationUser> gives us all the
    // ASP.NET Core Identity tables (AspNetUsers, AspNetRoles, AspNetUserRoles, ...)
    // in addition to our own application tables (Courses, Enrollments).
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; } = default!;
        public DbSet<Enrollment> Enrollments { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Enforce "a student can register for only one course" at the DB level:
            // one enrollment row per student.
            builder.Entity<Enrollment>()
                .HasIndex(e => e.StudentId)
                .IsUnique();

            // If a course is deleted, remove its enrollments too.
            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

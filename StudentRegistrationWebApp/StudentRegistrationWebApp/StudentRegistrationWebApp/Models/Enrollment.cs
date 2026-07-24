using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentRegistrationWebApp.Models
{
    // Links a Student (ApplicationUser) to the single Course they registered for.
    // The one-course-per-student rule is enforced two ways:
    //   1. A unique index on StudentId (configured in ApplicationDbContext).
    //   2. A runtime check in the EnrollmentsController before inserting.
    public class Enrollment
    {
        public int Id { get; set; }

        // FK to AspNetUsers (the student).
        [Required]
        public string StudentId { get; set; } = string.Empty;

        [ForeignKey(nameof(StudentId))]
        public ApplicationUser? Student { get; set; }

        // FK to Courses.
        [Required]
        public int CourseId { get; set; }

        [ForeignKey(nameof(CourseId))]
        public Course? Course { get; set; }

        [Display(Name = "Enrolled On")]
        public DateTime EnrolledOn { get; set; } = DateTime.Now;
    }
}

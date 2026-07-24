using System.ComponentModel.DataAnnotations;

namespace StudentRegistrationWebApp.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Course Code")]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Course Title")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Instructor")]
        [StringLength(100)]
        public string Instructor { get; set; } = string.Empty;

        [Display(Name = "Credits")]
        [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
        public int Credits { get; set; }

        // Navigation property: the students enrolled in this course.
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}

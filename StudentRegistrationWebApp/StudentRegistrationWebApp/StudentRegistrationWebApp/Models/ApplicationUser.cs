using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace StudentRegistrationWebApp.Models
{
    // We extend the built-in IdentityUser so that every registered user
    // (Administrator or Student) can also store a few profile details.
    // IdentityUser already gives us: Id, UserName, Email, PasswordHash, PhoneNumber, etc.
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [Display(Name = "Full Name")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Address")]
        [StringLength(250)]
        public string? Address { get; set; }

        // Navigation property: a student may have (at most) one enrollment.
        public Enrollment? Enrollment { get; set; }
    }
}

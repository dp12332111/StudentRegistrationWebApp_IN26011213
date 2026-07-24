using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRegistrationWebApp.Data;
using StudentRegistrationWebApp.Models;

namespace StudentRegistrationWebApp.Controllers
{
    // Only Students can register for a course.
    [Authorize(Roles = SeedData.StudentRole)]
    public class EnrollmentsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // "Register for Course" page: shows the courses available to enroll in.
        // If the student has already registered, we redirect them to their profile.
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            bool alreadyEnrolled = await _context.Enrollments.AnyAsync(e => e.StudentId == user.Id);
            if (alreadyEnrolled)
            {
                TempData["InfoMessage"] = "You have already registered for a course. A student can register for only one course.";
                return RedirectToAction("Index", "Profile");
            }

            var courses = await _context.Courses.OrderBy(c => c.Code).ToListAsync();
            return View(courses);
        }

        // Enroll the current student in the chosen course (enforces one course only).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Guard: a student may register for only one course.
            bool alreadyEnrolled = await _context.Enrollments.AnyAsync(e => e.StudentId == user.Id);
            if (alreadyEnrolled)
            {
                TempData["InfoMessage"] = "You have already registered for a course.";
                return RedirectToAction("Index", "Profile");
            }

            var course = await _context.Courses.FindAsync(courseId);
            if (course == null) return NotFound();

            _context.Enrollments.Add(new Enrollment
            {
                StudentId = user.Id,
                CourseId = course.Id,
                EnrolledOn = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"You have successfully registered for {course.Title}.";
            return RedirectToAction("Index", "Profile");
        }
    }
}

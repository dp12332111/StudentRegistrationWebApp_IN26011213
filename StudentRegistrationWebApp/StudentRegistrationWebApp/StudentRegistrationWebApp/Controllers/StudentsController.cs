using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentRegistrationWebApp.Data;
using StudentRegistrationWebApp.Models;

namespace StudentRegistrationWebApp.Controllers
{
    // Entire controller is restricted to the Administrator role.
    // A Student trying to reach /Students is sent to Access Denied.
    [Authorize(Roles = SeedData.AdministratorRole)]
    public class StudentsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public StudentsController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // List every user in the Student role, along with the course (if any)
        // they have registered for.
        public async Task<IActionResult> Index()
        {
            var students = await _userManager.GetUsersInRoleAsync(SeedData.StudentRole);

            var enrollments = await _context.Enrollments
                .Include(e => e.Course)
                .ToListAsync();

            var model = students
                .OrderBy(s => s.FullName)
                .Select(s => new StudentListItem
                {
                    FullName = s.FullName,
                    Email = s.Email ?? string.Empty,
                    PhoneNumber = s.PhoneNumber,
                    EnrolledCourse = enrollments.FirstOrDefault(e => e.StudentId == s.Id)?.Course?.Title
                })
                .ToList();

            return View(model);
        }
    }

    // Small presentation model for the student list.
    public class StudentListItem
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? EnrolledCourse { get; set; }
    }
}

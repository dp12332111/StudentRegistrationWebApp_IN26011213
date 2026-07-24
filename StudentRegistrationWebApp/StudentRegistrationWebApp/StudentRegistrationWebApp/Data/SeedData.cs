using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentRegistrationWebApp.Models;

namespace StudentRegistrationWebApp.Data
{
    // Runs once at start-up (called from Program.cs). It:
    //   1. Applies any pending EF Core migrations.
    //   2. Creates the "Administrator" and "Student" roles if missing.
    //   3. Creates the manual Administrator account if missing.
    //   4. Adds a few sample courses so there is data to see immediately.
    public static class SeedData
    {
        // ---- Administrator credentials (this is the "manually created" admin) ----
        public const string AdminEmail = "admin@srwa.com";
        public const string AdminPassword = "Admin@123";

        public const string AdministratorRole = "Administrator";
        public const string StudentRole = "Student";

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. Apply migrations (creates the database + all tables if needed).
            await context.Database.MigrateAsync();

            // 2. Roles
            foreach (var role in new[] { AdministratorRole, StudentRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 3. Administrator account (created manually / by seeding)
            var admin = await userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true,
                    FullName = "System Administrator"
                };

                var result = await userManager.CreateAsync(admin, AdminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, AdministratorRole);
                }
            }

            // 4. Sample courses
            if (!await context.Courses.AnyAsync())
            {
                context.Courses.AddRange(
                    new Course { Code = "CS101", Title = "Introduction to Programming", Instructor = "Dr. Rao", Credits = 4, Description = "Fundamentals of programming using C#." },
                    new Course { Code = "CS201", Title = "Data Structures", Instructor = "Dr. Mehta", Credits = 4, Description = "Arrays, lists, trees, graphs and their applications." },
                    new Course { Code = "CS301", Title = "Database Management Systems", Instructor = "Dr. Iyer", Credits = 3, Description = "Relational model, SQL, normalization and transactions." },
                    new Course { Code = "CS401", Title = "Web Development with ASP.NET Core", Instructor = "Dr. Nair", Credits = 3, Description = "Building modern web applications with MVC and Identity." }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}

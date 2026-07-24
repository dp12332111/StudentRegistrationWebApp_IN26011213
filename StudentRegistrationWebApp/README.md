# Student Registration Web App — Authentication & Authorization

An ASP.NET Core MVC (.NET 8) application that extends `StudentRegistrationWebApp`
with **Authentication, Authorization, and Role-Based Navigation** using
ASP.NET Core Identity.

---

## 1. Prerequisites

- Visual Studio 2022 (17.8+) with the **ASP.NET and web development** workload
- .NET 8 SDK
- SQL Server LocalDB (installed with Visual Studio) — or edit the connection
  string in `appsettings.json` to point at your SQL Server instance

---

## 2. How to run

1. Open `StudentRegistrationWebApp.csproj` (or the folder) in Visual Studio.
2. Open **Tools > NuGet Package Manager > Package Manager Console** and run:

   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

   (This creates the database with all Identity tables + `Courses` and
   `Enrollments`.)

3. Press **F5**.

On first start the app automatically seeds:

- Roles: **Administrator**, **Student**
- A manual Administrator account
- Four sample courses

### Administrator login (created automatically)

| Field    | Value             |
|----------|-------------------|
| Email    | `admin@srwa.com`  |
| Password | `Admin@123`       |

Register any new account through the **Register** page — it becomes a **Student**
automatically.

> Note: The layout loads Bootstrap and jQuery from a CDN, so keep an internet
> connection when running, or replace the CDN links in
> `Views/Shared/_Layout.cshtml` and `_ValidationScriptsPartial.cshtml` with local
> `wwwroot/lib` files.

---

## 3. Where each requirement is implemented

### Part 1 — Authentication
| Requirement | Location |
|---|---|
| Individual Accounts / Identity enabled | `Program.cs` (`AddIdentity<ApplicationUser, IdentityRole>`) |
| Administrator account created manually | `Data/SeedData.cs` |
| Register & Login | `Controllers/AccountController.cs`, `Views/Account/Register.cshtml`, `Login.cshtml` |
| New user auto-assigned **Student** role | `AccountController.Register` → `AddToRoleAsync(user, "Student")` |
| Logged-in user's email in nav bar | `Views/Shared/_Layout.cshtml` (`@User.Identity?.Name`) |

### Part 2 — Authorization
| Requirement | Location |
|---|---|
| Admin: view/add/edit/delete courses | `Controllers/CoursesController.cs` (`[Authorize(Roles="Administrator")]`) |
| Admin: view all students | `Controllers/StudentsController.cs` |
| Student: view courses, register for **one** course | `EnrollmentsController.cs` (unique index + runtime check) |
| Student: view/edit own profile, logout | `ProfileController.cs`, `AccountController.Logout` |
| Student cannot manage courses / see other students | role attributes on the controllers above |

### Part 3 — Navigation Menu
Role-based links: `Views/Shared/_Layout.cshtml`
("Register for Course" only shows when the student has **not** enrolled).

### Part 4 — Security
- Authorization attributes on every restricted action.
- `Program.cs` `ConfigureApplicationCookie` sets `AccessDeniedPath`.
- Anonymous can view Home + Course list (`[AllowAnonymous]` on
  `HomeController.Index` and `CoursesController.Index/Details`).
- Direct-URL access to restricted pages → redirected to Access Denied.

### Part 5 — User Interface
- Welcome message: `Views/Home/Index.cshtml` + login success message.
- Email in nav bar: `_Layout.cshtml`.
- Success messages (register/login/logout/course registration): TempData +
  `Views/Shared/_StatusMessage.cshtml`.
- Access Denied page: `Views/Account/AccessDenied.cshtml`.
- Student Profile page: `Views/Profile/Index.cshtml`.

---

## 4. Project structure

```
StudentRegistrationWebApp/
├── Program.cs                     # Identity, roles, cookie paths, seeding, routing
├── appsettings.json               # Connection string
├── Controllers/
│   ├── HomeController.cs
│   ├── AccountController.cs        # Register / Login / Logout / AccessDenied
│   ├── CoursesController.cs        # Anonymous list; admin CRUD
│   ├── StudentsController.cs       # Admin-only student list
│   ├── ProfileController.cs        # Student profile view/edit
│   └── EnrollmentsController.cs    # Student registers for one course
├── Models/
│   ├── ApplicationUser.cs          # IdentityUser + profile fields
│   ├── Course.cs
│   ├── Enrollment.cs
│   └── ViewModels/                 # Register / Login / EditProfile
├── Data/
│   ├── ApplicationDbContext.cs     # IdentityDbContext + Courses + Enrollments
│   └── SeedData.cs                 # Roles, admin, sample courses
└── Views/                          # Home, Account, Courses, Students, Profile, Enrollments, Shared
```

---

## 5. Screenshots you need to submit (do these on your machine)

Run the app and capture:

1. **SQL Server database** — In VS: *View > SQL Server Object Explorer*, expand
   `(localdb)\MSSQLLocalDB > Databases > StudentRegistrationWebAppDb > Tables`.
   Screenshot showing `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `Courses`,
   `Enrollments`.
2. **Administrator Navigation** — log in as admin; screenshot the nav bar.
3. **Student Navigation** — register/log in as a student; screenshot the nav bar.
4. **Anonymous Navigation** — log out; screenshot the nav bar.
5. **Successful Login** — the green success message after logging in.
6. **Successful Course Registration** — the message after a student registers for a course.
7. **Access Denied page** — as a student, type `/Students` or `/Courses/Create`
   in the URL and screenshot the Access Denied page.
8. **Student Profile page** — the "My Profile" page.

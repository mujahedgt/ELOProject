using ELOProject.Data;
using ELOProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace ELOProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Login
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Admin/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var admin = await _context.AdminUsers
                    .FirstOrDefaultAsync(a => a.Username == model.Username && a.IsActive);

                if (admin == null)
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                    return View(model);
                }

                // Verify password
                if (!VerifyPassword(model.Password, admin.PasswordHash))
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                    return View(model);
                }

                // Update last login
                admin.LastLogin = DateTime.Now;
                await _context.SaveChangesAsync();

                // Create claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, admin.Username),
                    new Claim(ClaimTypes.NameIdentifier, admin.AdminId.ToString()),
                    new Claim(ClaimTypes.Email, admin.Email),
                    new Claim(ClaimTypes.Role, admin.Role),
                    new Claim("FullName", admin.FullName)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(8)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                _logger.LogInformation($"Admin {admin.Username} logged in successfully.");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during admin login");
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
                return View(model);
            }
        }

        // GET: Admin/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // GET: Admin/Dashboard
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Dashboard()
        {
            var stats = new
            {
                TotalSchools = await _context.Schools.CountAsync(),
                TotalTeams = await _context.Teams.CountAsync(),
                PendingApprovals = await _context.Schools.CountAsync(s => !s.IsApproved),
                TotalStudents = await _context.Students.CountAsync(),
                RecentRegistrations = await _context.Teams
                    .Include(t => t.School)
                    .OrderByDescending(t => t.RegistrationDate)
                    .Take(5)
                    .ToListAsync()
            };

            return View(stats);
        }

        // GET: Admin/ManageTeams
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> ManageTeams(string searchTerm = null, bool? approved = null)
        {
            var query = _context.Teams
                .Include(t => t.School)
                .Include(t => t.Students)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(t =>
                    t.TeamName.Contains(searchTerm) ||
                    t.School.SchoolName.Contains(searchTerm));
            }

            if (approved.HasValue)
            {
                query = query.Where(t => t.School.IsApproved == approved.Value);
            }

            var teams = await query
                .OrderByDescending(t => t.RegistrationDate)
                .ToListAsync();

            ViewData["SearchTerm"] = searchTerm;
            ViewData["ApprovedFilter"] = approved;

            return View(teams);
        }

        // POST: Admin/ApproveTeam
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveTeam(int teamId)
        {
            try
            {
                var team = await _context.Teams
                    .Include(t => t.School)
                    .FirstOrDefaultAsync(t => t.TeamId == teamId);

                if (team == null)
                {
                    return NotFound();
                }

                team.School.IsApproved = true;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Team '{team.TeamName}' from '{team.School.SchoolName}' approved by admin.");

                TempData["SuccessMessage"] = $"Team '{team.TeamName}' has been approved successfully!";
                return RedirectToAction("ManageTeams");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving team");
                TempData["ErrorMessage"] = "An error occurred while approving the team.";
                return RedirectToAction("ManageTeams");
            }
        }

        // POST: Admin/RejectTeam
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectTeam(int teamId)
        {
            try
            {
                var team = await _context.Teams
                    .Include(t => t.School)
                    .FirstOrDefaultAsync(t => t.TeamId == teamId);

                if (team == null)
                {
                    return NotFound();
                }

                team.School.IsApproved = false;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Team '{team.TeamName}' from '{team.School.SchoolName}' rejected by admin.");

                TempData["SuccessMessage"] = $"Team '{team.TeamName}' approval has been revoked.";
                return RedirectToAction("ManageTeams");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting team");
                TempData["ErrorMessage"] = "An error occurred while rejecting the team.";
                return RedirectToAction("ManageTeams");
            }
        }

        // GET: Admin/TeamDetails
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> TeamDetails(int id)
        {
            var team = await _context.Teams
                .Include(t => t.School)
                .Include(t => t.Students.OrderBy(s => s.BoothNumber).ThenBy(s => s.OrderInBooth))
                .FirstOrDefaultAsync(t => t.TeamId == id);

            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // POST: Admin/DeleteTeam
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTeam(int teamId)
        {
            try
            {
                var team = await _context.Teams
                    .Include(t => t.Students)
                    .FirstOrDefaultAsync(t => t.TeamId == teamId);

                if (team == null)
                {
                    return NotFound();
                }

                _context.Teams.Remove(team);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Team ID {teamId} deleted by admin.");

                TempData["SuccessMessage"] = "Team has been deleted successfully!";
                return RedirectToAction("ManageTeams");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting team");
                TempData["ErrorMessage"] = "An error occurred while deleting the team.";
                return RedirectToAction("ManageTeams");
            }
        }

        // Helper method to verify password
        private bool VerifyPassword(string password, string passwordHash)
        {
            // Simple hash comparison (in production, use BCrypt or similar)
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }

        // Helper method to hash password
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }
}
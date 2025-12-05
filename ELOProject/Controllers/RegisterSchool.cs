using ELOProject.Data;
using ELOProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELOProject.Controllers
{
    public class RegisterSchoolController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RegisterSchoolController> _logger;

        public RegisterSchoolController(ApplicationDbContext context, ILogger<RegisterSchoolController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: RegisterSchool
        public IActionResult Index()
        {
            return View(new SchoolRegistrationViewModel());
        }

        // POST: RegisterSchool/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(SchoolRegistrationViewModel model)
        {
            // Custom validation: Check if there's at least one student per booth
            if (model.Students == null || model.Students.Count == 0)
            {
                ModelState.AddModelError("", "Please add at least one student to each booth.");
                return View("Index", model);
            }

            var boothsWithStudents = model.Students.Select(s => s.BoothNumber).Distinct().ToList();
            if (boothsWithStudents.Count < 4)
            {
                var missingBooths = new List<string>();
                if (!boothsWithStudents.Contains(1)) missingBooths.Add("Grammar");
                if (!boothsWithStudents.Contains(2)) missingBooths.Add("Vocabulary");
                if (!boothsWithStudents.Contains(3)) missingBooths.Add("Reading");
                if (!boothsWithStudents.Contains(4)) missingBooths.Add("Speaking");

                ModelState.AddModelError("", $"Please add at least one student to these booths: {string.Join(", ", missingBooths)}");
                return View("Index", model);
            }

            //if (!ModelState.IsValid)
            //{
            //    return View("Index", model);
            //}

            try
            {
                // Check if school already exists
                var existingSchool = await _context.Schools
                    .FirstOrDefaultAsync(s => s.SchoolName == model.SchoolName && s.City == model.SchoolCity);

                School school;

                if (existingSchool != null)
                {
                    // Use existing school
                    school = existingSchool;
                }
                else
                {
                    // Create new school
                    school = new School
                    {
                        SchoolName = model.SchoolName,
                        City = model.SchoolCity,
                        Region = model.SchoolRegion,
                        ContactPerson = model.ContactPerson,
                        ContactEmail = model.ContactEmail,
                        ContactPhone = model.ContactPhone,
                        RegistrationDate = DateTime.Now,
                        IsApproved = false
                    };

                    _context.Schools.Add(school);
                    await _context.SaveChangesAsync();
                }

                // Create team
                var team = new Team
                {
                    TeamName = model.TeamName,
                    SchoolId = school.SchoolId,
                    RegistrationDate = DateTime.Now,
                    IsActive = true
                };

                _context.Teams.Add(team);
                await _context.SaveChangesAsync();

                // Create students - with ordering by booth
                var studentsList = new List<Student>();

                foreach (var booth in new[] { 1, 2, 3, 4 })
                {
                    var boothStudents = model.Students
                        .Where(s => s.BoothNumber == booth)
                        .OrderByDescending(s => s.IsPrimary) // Primary students first
                        .ToList();

                    int orderInBooth = 1;
                    foreach (var studentDto in boothStudents)
                    {
                        var student = new Student
                        {
                            FullName = studentDto.FullName,
                            Age = studentDto.Age,
                            Grade = studentDto.Grade,
                            TeamId = team.TeamId,
                            AssignedSkill = studentDto.AssignedSkill,
                            BoothNumber = studentDto.BoothNumber,
                            IsPrimary = studentDto.IsPrimary,
                            OrderInBooth = orderInBooth++
                        };
                        studentsList.Add(student);
                    }
                }

                _context.Students.AddRange(studentsList);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"School '{school.SchoolName}' registered team '{team.TeamName}' with {studentsList.Count} students.");

                // Redirect to success page
                return RedirectToAction("Success", new { teamId = team.TeamId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while registering school team");
                ModelState.AddModelError("", "An error occurred while processing your registration. Please try again.");
                return View("Index", model);
            }
        }

        // GET: RegisterSchool/Success
        public async Task<IActionResult> Success(int teamId)
        {
            var team = await _context.Teams
                .Include(t => t.School)
                .Include(t => t.Students.OrderBy(s => s.BoothNumber).ThenBy(s => s.OrderInBooth))
                .FirstOrDefaultAsync(t => t.TeamId == teamId);

            if (team == null)
            {
                return NotFound();
            }

            return View("Index");
        }

        // GET: RegisterSchool/ViewRegistrations (Admin view)
        public async Task<IActionResult> ViewRegistrations()
        {
            var teams = await _context.Teams
                .Include(t => t.School)
                .Include(t => t.Students)
                .OrderByDescending(t => t.RegistrationDate)
                .ToListAsync();

            return View(teams);
        }

        // GET: RegisterSchool/Details/{id}
        public async Task<IActionResult> Details(int id)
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
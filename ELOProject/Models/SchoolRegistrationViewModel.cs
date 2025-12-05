using System.ComponentModel.DataAnnotations;

namespace ELOProject.Models
{
    public class SchoolRegistrationViewModel
    {
        // School Information
        [Required(ErrorMessage = "School name is required")]
        [Display(Name = "School Name")]
        public string SchoolName { get; set; }

        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City")]
        public string SchoolCity { get; set; }

        [Required(ErrorMessage = "Region is required")]
        [Display(Name = "Region/Governorate")]
        public string SchoolRegion { get; set; }

        [Required(ErrorMessage = "Contact person is required")]
        [Display(Name = "Contact Person")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string ContactEmail { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public string ContactPhone { get; set; }

        // Team Information
        [Required(ErrorMessage = "Team name is required")]
        [Display(Name = "Team Name")]
        public string TeamName { get; set; }

        // Dynamic list of students - can have multiple per booth
        public List<StudentDto> Students { get; set; } = new List<StudentDto>();

        // Terms and Conditions
        [Required(ErrorMessage = "You must agree to the terms and conditions")]
        [Display(Name = "Agree to Terms")]
        public bool AgreeTerms { get; set; }

        // Helper method to get students by booth
        public List<StudentDto> GetStudentsByBooth(int boothNumber)
        {
            return Students?.Where(s => s.BoothNumber == boothNumber).ToList() ?? new List<StudentDto>();
        }

        // Validation: Must have at least one student per booth
        public bool HasStudentInAllBooths()
        {
            return Students != null &&
                   Students.Any(s => s.BoothNumber == 1) &&
                   Students.Any(s => s.BoothNumber == 2) &&
                   Students.Any(s => s.BoothNumber == 3) &&
                   Students.Any(s => s.BoothNumber == 4);
        }
    }
}

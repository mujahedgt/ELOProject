using System.ComponentModel.DataAnnotations;

namespace ELOProject.Models
{
    public class StudentDto
    {
        [Required(ErrorMessage = "Student name is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(10, 18, ErrorMessage = "Age must be between 10 and 18")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Grade is required")]
        public string Grade { get; set; }

        [Required]
        public int BoothNumber { get; set; }

        public string AssignedSkill { get; set; }

        public bool IsPrimary { get; set; } = true;
    }
}

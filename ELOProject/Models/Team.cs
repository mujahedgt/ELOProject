using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELOProject.Models
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }

        [Required]
        [StringLength(100)]
        public string TeamName { get; set; }

        [Required]
        public int SchoolId { get; set; }

        [ForeignKey("SchoolId")]
        public School School { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Race results
        public TimeSpan? TotalTime { get; set; }

        public int? Rank { get; set; }

        public DateTime? RaceDate { get; set; }

        // Navigation property - one team has many students (no limit on booth assignments)
        public ICollection<Student> Students { get; set; }
    }
}

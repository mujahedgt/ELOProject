using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELOProject.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [Required]
        [Range(10, 18)]
        public int Age { get; set; }

        [Required]
        [StringLength(20)]
        public string Grade { get; set; }

        [Required]
        public int TeamId { get; set; }

        [ForeignKey("TeamId")]
        public Team Team { get; set; }

        [Required]
        [StringLength(50)]
        public string AssignedSkill { get; set; } // Grammar, Vocabulary, Reading, Speaking

        [Required]
        public int BoothNumber { get; set; } // 1=Grammar, 2=Vocabulary, 3=Reading, 4=Speaking

        // For ordering students within the same booth (backup/alternates)
        public int OrderInBooth { get; set; } = 1; // 1=Primary, 2=Backup, 3=Alternate

        public bool IsPrimary { get; set; } = true; // Main participant vs backup

        // Individual performance
        public bool? AnsweredCorrectly { get; set; }

        public bool? UsedPenaltyQuestion { get; set; }

        public TimeSpan? IndividualTime { get; set; }
    }
}

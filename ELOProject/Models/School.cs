using System.ComponentModel.DataAnnotations;

namespace ELOProject.Models
{
    public class School
    {
        [Key]
        public int SchoolId { get; set; }

        [Required]
        [StringLength(200)]
        public string SchoolName { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [Required]
        [StringLength(100)]
        public string Region { get; set; }

        [Required]
        [StringLength(150)]
        public string ContactPerson { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string ContactEmail { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string ContactPhone { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public bool IsApproved { get; set; } = false;

        // Navigation property - one school can have multiple teams
        public ICollection<Team> Teams { get; set; }
    }

}

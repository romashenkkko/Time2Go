using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Time2Go.Enums;

namespace Time2Go.Models
{
    public class Experience
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid EmployeeProfileId { get; set; }

        [ForeignKey(nameof(EmployeeProfileId))]
        public EmployeeProfile EmployeeProfile { get; set; }

        [Required]
        public JobCategory JobCategory { get; set; }

        [Required]
        public ExperienceDuration Duration { get; set; }

        [MaxLength(2000)]
        public string Description { get; set; }
    }
}

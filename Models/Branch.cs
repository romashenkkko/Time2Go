using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Time2Go.Models
{
    public class Branch
    {
        [Key]
        public Guid Id { get; set; }

        // ===== RELATION TO BUSINESS =====
        [Required]
        public Guid BusinessProfileId { get; set; }

        [ForeignKey(nameof(BusinessProfileId))]
        public BusinessProfile BusinessProfile { get; set; }

        // ===== BRANCH DATA =====
        [Required, MaxLength(200)]
        public string Name { get; set; }
        // Example: "Downtown Restaurant", "Airport Cafe"

        [Required, MaxLength(300)]
        public string Address { get; set; }

        [MaxLength(50)]
        public string City { get; set; }

        [MaxLength(50)]
        public string Country { get; set; }

        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ===== NAVIGATION =====
        //public ICollection<JobVacancy> JobVacancies { get; set; } = new List<JobVacancy>();
    }
}

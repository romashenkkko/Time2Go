using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Time2Go.Enums;

namespace Time2Go.Models
{
    public class BusinessProfile
    {
        [Key]
        public Guid Id { get; set; }

        // ===== RELATION TO USER =====
        [Required]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        // ===== COMPANY DATA =====
        [Required]
        [MaxLength(200)]
        public string CompanyName { get; set; }

        [Required]
        [MaxLength(100)]
        public string ContactPersonName { get; set; }

        [Required]
        [MaxLength(100)]
        public string ContactPersonSurname { get; set; }

        [MaxLength(13)]
        public string IDNO { get; set; } // optional

        [Required]
        public CompanyCategory CompanyCategory { get; set; }

        [MaxLength(2000)]
        public string InfoForStaff { get; set; }

        //un business poate avea mai multe filiale care au nevoie de diferiti angajati
        public ICollection<Branch> Branches { get; set; } = new List<Branch>();



    }
}

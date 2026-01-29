using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Time2Go.Models
{
    public class EmployeeProfile
    {
        [Key]
        public Guid Id { get; set; }

        // ===== RELATION TO USER =====
        [Required]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        // ===== PERSONAL DATA =====
        [Required]
        [MaxLength(13)]
        public string IDNP { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Surname { get; set; }

        public DateTime DateOfBirth { get; set; }

        [MaxLength(1000)]
        public string AboutMe { get; set; }

        // ===== FILE REFERENCES =====
        public Guid? ProfilePictureFileId { get; set; }

        // ===== NAVIGATION =====
       public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
    }
}

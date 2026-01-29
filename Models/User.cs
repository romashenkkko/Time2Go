using System.ComponentModel.DataAnnotations;
using Time2Go.Enums;

namespace Time2Go.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public UserRole Role { get; set; }
        // Employee | Employer | Admin

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public EmployeeProfile EmployeeProfile { get; set; }
        public BusinessProfile BusinessProfile { get; set; }
    }
}

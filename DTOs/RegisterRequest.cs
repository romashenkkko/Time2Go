using System.ComponentModel.DataAnnotations;
using Time2Go.Enums;

namespace Time2Go.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public UserRole Role { get; set; }


        // Employee | Employer
    }
}

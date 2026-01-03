using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Infra.DTOs
{
    public class RegistrationFormDto
    {
        public string? UserName { get; set; }

        public string? PhoneNumber { get; set; }
        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public Domain.Models.Enum.UserRole Role { get; set; }
    }

}

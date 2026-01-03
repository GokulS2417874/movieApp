using System.ComponentModel.DataAnnotations;

namespace Infrastructure.DTOs
{
    public class ForgotPasswordDto
    {
        [Required]
        public string Email { get; set; } = null!;
    }
}

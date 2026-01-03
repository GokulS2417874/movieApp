using Domain.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace MovieBookingApi.Models
{
    public  class Users
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public UserRole Role { get; set; }

        // 🔽 MAKE NULLABLE
        public string? UserName { get; set; }

        public string? ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
    }

}
